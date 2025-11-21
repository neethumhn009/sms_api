using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StudentTransportationDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class StudentTransportationAllocationRepository : IStudentTransportAllocation
    {
        private readonly ApplicationDbContext _context;

        public StudentTransportationAllocationRepository(ApplicationDbContext context)
        {

            _context = context;
        }
        public async Task<StudentTransportAllocation?> AssignStudentToBusAsync(int studentId, StudentTransportAllocation studentTransportAllocation, string rfidNumber, int schoolId)
        {
            // Retrieve the student with bus facility enabled
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.IsBusFacilityEnabled);

            if (student == null)
                return null; // Student does not exist or bus facility is not enabled

            // Retrieve the bus route and pickup point
            var busRoute = await _context.BusRoutes.FirstOrDefaultAsync(br => br.RouteId == studentTransportAllocation.BusRouteId);
            var pickUpPoint = await _context.BoardingPoints.FirstOrDefaultAsync(pp => pp.BoardingPointId == studentTransportAllocation.BoardingPointId);

            if (busRoute == null || pickUpPoint == null)
                return null; // Invalid bus route or pickup point
            var isValidPickupPoint = await _context.RouteBoardingPoints
                .AnyAsync(rbp => rbp.RouteId == studentTransportAllocation.BusRouteId
                              && rbp.BoardingPointId == studentTransportAllocation.BoardingPointId);

            if (!isValidPickupPoint)
            {
                throw new KeyNotFoundException ("The PickupPoint is not Assigned to this route." );
            }
            // Check if the student already has an active transport allocation
            var existingAllocation = await _context.StudentTransportAllocations
                .FirstOrDefaultAsync(sta => sta.StudentId == studentId && sta.IsActive);

            if (existingAllocation != null)
            {
                // Update existing allocation details
                existingAllocation.BusRouteId = studentTransportAllocation.BusRouteId;
                existingAllocation.BoardingPointId = studentTransportAllocation.BoardingPointId;
                existingAllocation.AllocationDate = DateTime.UtcNow; // Update allocation date
                existingAllocation.IsActive = true;

                _context.StudentTransportAllocations.Update(existingAllocation);
            }
            else
            {
                // Create a new transport allocation if none exists
                studentTransportAllocation.AllocationDate = DateTime.UtcNow;
                studentTransportAllocation.IsActive = true;
                studentTransportAllocation.StudentId = studentId;

                _context.StudentTransportAllocations.Add(studentTransportAllocation);
            }

            // Check if RFID already exists for the student
            var existingRfid = await _context.StudentRFIDs
                .FirstOrDefaultAsync(r => r.StudentId == studentId);

            if (existingRfid != null)
            {
                // Update existing RFID details
                existingRfid.StudentRFIDNumber = rfidNumber;
                existingRfid.LastModifiedDate = DateTime.UtcNow;

                _context.StudentRFIDs.Update(existingRfid);
            }
            else
            {
                // Create a new RFID entry
                var newRfid = new StudentRFID
                {
                    StudentId = studentId,
                    SchoolId = schoolId,
                    StudentRFIDNumber = rfidNumber,
                    CreatedDate = DateTime.UtcNow,
                    LastModifiedDate = DateTime.UtcNow
                };

                _context.StudentRFIDs.Add(newRfid);
            }

            // Save all changes
            await _context.SaveChangesAsync();

            // Retrieve and return the updated or created allocation with related data
            var studentAllocation = await _context.StudentTransportAllocations
                .Include(st => st.Student)
                    .ThenInclude(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .Include(st => st.Student.Class)
                    .ThenInclude(c => c!.Assignteachers)
                .Include(st => st.Student.Division)
                .Include(st => st.BusRoutes)
                .FirstOrDefaultAsync(sta => sta.StudentId == studentId && sta.IsActive);

            return studentAllocation;
        }



        public async Task<List<Student>> ListStudentNeedsTransportationAsync(int SchoolId)
        {
            var students = await _context.Students
                .Include(s => s.ParentStudents)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Include(s => s.StudentTransportAllocations)
                    .ThenInclude(st => st.BusRoutes)
                .Where(s => s.SchoolId == SchoolId && s.IsBusFacilityEnabled && s.StudentTransportAllocations.IsActive)
                .ToListAsync();

            return students;
        }

        public async Task<IEnumerable<Student>> SearchAllocationsAsync(StudentTransportAllocationFilterDto searchDto)
        {
            IQueryable<Student> query = _context.Students
               .Include(s => s.Class)
                .ThenInclude(s => s!.Divisions)
                .Include(s => s.StudentTransportAllocations)
                    .ThenInclude(s => s.BusRoutes)
                .Where(s => s.SchoolId == searchDto.SchoolId)
                ;

            // Apply filters only if search criteria are provided
            if (!string.IsNullOrWhiteSpace(searchDto.StudentFirstName))
            {
                query = query.Where(sta => sta.FirstName != null &&
                                           sta.FirstName.ToLower().Contains(searchDto.StudentFirstName.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(searchDto.StudentLastName))
            {
                query = query.Where(sta => sta.LastName != null &&
                                           sta.LastName.ToLower().Contains(searchDto.StudentLastName.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(searchDto.AdmissionNumber))
            {
                query = query.Where(sta => sta.AdmissionNumber != null &&
                                           sta.AdmissionNumber.ToLower().Contains(searchDto.AdmissionNumber.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(searchDto.StudentCode))
            {
                query = query.Where(sta => (sta.StudentCodePrefix + sta.StudentCodeNumber).ToLower().Contains(searchDto.StudentCode.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(searchDto.BusRouteName))
            {
                query = query.Where(sta => sta.StudentTransportAllocations.BusRoutes != null &&
                                           sta.StudentTransportAllocations.BusRoutes.RouteName != null &&
                                           sta.StudentTransportAllocations.BusRoutes.RouteName.ToLower().Contains(searchDto.BusRouteName.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(searchDto.BusRouteNo))
            {
                query = query.Where(sta => sta.StudentTransportAllocations.BusRoutes != null &&
                                           sta.StudentTransportAllocations.BusRoutes.RouteNo != null &&
                                           sta.StudentTransportAllocations.BusRoutes.RouteNo.ToLower().Contains(searchDto.BusRouteNo.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(searchDto.ClassName))
            {
                query = query.Where(sta => sta.Class != null &&
                                           sta.Class.Name.ToLower().Contains(searchDto.ClassName.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(searchDto.DivisionName))
            {
                query = query.Where(sta => sta.Division != null &&
                                           sta.Division != null && sta.Division.Name.ToLower().Contains(searchDto.DivisionName.ToLower()));
            }

            // Execute the query and return the results as a list
            return await query.ToListAsync();
        }
        public async Task<RouteDTO?> GetRouteByBoardingPointIdAsync(int boardingPointId)
        {
            return await _context.RouteBoardingPoints
                .Where(rbp => rbp.BoardingPointId == boardingPointId)
                .Select(rbp => new RouteDTO
                {
                    RouteId = rbp.RouteId,
                    Routecode=rbp.Route.RouteNo,
                    RouteName = rbp.Route.RouteName
                })
                .FirstOrDefaultAsync();
        }
       public async Task<PickDTO?>GetpickuppointIdAsync(int routeId)
             {
            return await _context.RouteBoardingPoints.Where(p => p.RouteId == routeId).Select(p => new PickDTO
            {
                pickuppointId = p.BoardingPointId,
                PickuppointName = p.BoardingPoint.BoardingPointName
            }).FirstOrDefaultAsync();
        }
        public async Task<StudentTransportAllocation?> UpdateStudentTransportAllocationAsync(int AllocationId, StudentTransportAllocation studentTransportAllocation, string rfidNumber, int schoolId)
        {
            var transportAllocation = await _context.StudentTransportAllocations
                .FirstOrDefaultAsync(sta => sta.AllocationId == AllocationId);

            if (transportAllocation is null)
                throw new Exception("Allocation details not found");

            transportAllocation.StudentId = studentTransportAllocation.StudentId;
            transportAllocation.BusRouteId = studentTransportAllocation.BusRouteId;
            transportAllocation.BoardingPointId = studentTransportAllocation.BoardingPointId;
            transportAllocation.TravelDistance = studentTransportAllocation.TravelDistance;
            transportAllocation.AllocationDate = DateTime.UtcNow; // Optional: Update allocation date

            // RFID handling
            var existingRfid = await _context.StudentRFIDs
                .FirstOrDefaultAsync(r => r.StudentId == studentTransportAllocation.StudentId);

            if (existingRfid != null)
            {
                existingRfid.StudentRFIDNumber = rfidNumber;
                existingRfid.LastModifiedDate = DateTime.UtcNow;
                _context.StudentRFIDs.Update(existingRfid);
            }
            else
            {
                var newRfid = new StudentRFID
                {
                    StudentId = studentTransportAllocation.StudentId,
                    SchoolId = schoolId,
                    StudentRFIDNumber = rfidNumber,
                    CreatedDate = DateTime.UtcNow,
                    LastModifiedDate = DateTime.UtcNow
                };
                _context.StudentRFIDs.Add(newRfid);
            }

            await _context.SaveChangesAsync();

            var createdStudentAllocation = await _context.StudentTransportAllocations
                .Include(st => st.Student)
                    .ThenInclude(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .Include(st => st.Student.Class)
                    .ThenInclude(c => c!.Assignteachers)
                .Include(st => st.Student.Division)
                .Include(st => st.BusRoutes)
                .Include(st => st.BoardingPoint)
                .FirstOrDefaultAsync(sta => sta.StudentId == studentTransportAllocation.StudentId && sta.IsActive);

            return createdStudentAllocation;
        }


        public async Task<string?> DeleteStudentTransportAllocationAsync(int AllocationId)
        {
            var transportAllocation = await _context.StudentTransportAllocations.FirstOrDefaultAsync(sta => sta.AllocationId == AllocationId);
            if (transportAllocation is null) throw new Exception("Allocation details not found");

            _context.StudentTransportAllocations.Remove(transportAllocation);

            await _context.SaveChangesAsync();
            return "Record deleted";
        }

        public async Task<StudentTransportAllocation?> GetStudentTransportDetails(int studentId, int allocationId)
        {
            var transportAllocation = await _context.StudentTransportAllocations
            .Include(sta => sta.Student)
                .ThenInclude(s=> s.Class)
            .Include(sta => sta.Student)
                .ThenInclude(s => s.Division)
            .Include(sta=> sta.BusRoutes)
            .Include(sta => sta.BoardingPoint)
            .FirstOrDefaultAsync(sta => sta.AllocationId == allocationId && sta.StudentId == studentId);
            if (transportAllocation is null) throw new Exception("Allocation details not found");

            return transportAllocation;
        }

        public async Task<StudentTransportAllocation?> GetStudentTransportDetailsByStudentId(int studentId)
        {
            var transportAllocation = await _context.StudentTransportAllocations
                .Include(sta => sta.Student)
                    .ThenInclude(s => s.Class)
                .Include(sta => sta.Student)
                    .ThenInclude(s => s.Division)
                .Include(sta => sta.BusRoutes)
                .Include(sta => sta.BoardingPoint)
                .Where(sta => sta.StudentId == studentId)
                .OrderByDescending(sta => sta.AllocationId) // latest allocation if multiple
                .FirstOrDefaultAsync();

            if (transportAllocation is null)
                throw new Exception("Transport details not found for the student.");

            return transportAllocation;
        }

    }
}
