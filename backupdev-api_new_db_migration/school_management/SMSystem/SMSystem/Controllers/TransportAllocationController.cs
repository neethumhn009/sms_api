using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StudentTransportation;
using SMSystem.Entity.ModelDTO.StudentTransportationDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransportAllocationController : ControllerBase
    {
        private readonly IStudentTransportAllocation _studentTransportAllocation;
        private readonly AssignteacherInterface _classTeacher;
        private readonly IParentStudent _parentStudentInterface;
        private readonly ApplicationDbContext _context;
        public TransportAllocationController(IStudentTransportAllocation studentTransportAllocation, AssignteacherInterface classTeacher, IParentStudent parentStudentInterface, ApplicationDbContext context)
        {
            _studentTransportAllocation = studentTransportAllocation;
            _classTeacher = classTeacher;
            _parentStudentInterface = parentStudentInterface;
            _context = context;

        }


        [HttpGet("get-student-required-transportation/{SchoolId:int}")]
        public async Task<IActionResult> GetStudentRequiedTransportation([FromRoute] int SchoolId)
        {
            var students = await _studentTransportAllocation.ListStudentNeedsTransportationAsync(SchoolId);

            var convertedStudents = new List<GetStudentTransportationDto>(); // Create a list to store the converted data

            foreach (var stu in students)
            {
                Applicationuser classTeacher = await _classTeacher.GetClassTeacher(stu.ClassId, stu.DivisionId); // Get class teacher details
                Parent parent = await _parentStudentInterface.GetParent(stu.StudentId); // Get parent details

                var studentDto = stu.getStudentTransportationDto();

                studentDto.ClassTeacherName = classTeacher != null
                    ? classTeacher.FirstName + " " + classTeacher.LastName
                    : "No teacher assigned";

                studentDto.ClassTeacherContactNumber = classTeacher != null
                    ? classTeacher.PhoneNumber
                    : "No contact number found";

                studentDto.ParentName = parent != null
                    ? parent.FirstName + " " + parent.LastName
                    : "No Parent Info";

                studentDto.ParentContactNumber = parent != null
                    ? parent.PhoneNumber
                    : "No contact number found";

                convertedStudents.Add(studentDto); // Add the updated student data
            }

            return Ok(convertedStudents);
        }


        [HttpPost("assign-student-to-bus")]
        public async Task<IActionResult> AssignStudentToBus([FromBody] AssignStudentToTransportation assignStudentToTransportation)
        {
            try
            {
                if (assignStudentToTransportation == null)
                    return BadRequest(new { message = "Invalid input data" });

                var convertedAssignDto = assignStudentToTransportation.ToAssignTransport();

                // Attempt to assign the student to a bus and save the RFID data
                var assignedStudent = await _studentTransportAllocation.AssignStudentToBusAsync(
                    convertedAssignDto.StudentId,
                    convertedAssignDto,
                    assignStudentToTransportation.RFIDNumber,  // Pass RFID number
                    assignStudentToTransportation.SchoolId     // Pass School ID
                );

                if (assignedStudent == null)
                    return BadRequest(new { message = "Verify that student information is correct or student is already assigned to a bus or the passing fields are correct" });

                // Retrieve class teacher details
                var classTeacher = await _classTeacher.GetClassTeacher(assignedStudent.Student?.ClassId ?? 0, assignedStudent.Student?.DivisionId ?? 0);
                var teacherFullName = $"{classTeacher?.FirstName ?? ""} {classTeacher?.LastName ?? ""}".Trim();
                var teacherContactNumber = classTeacher?.PhoneNumber ?? "No Contact Info";

                // Retrieve parent details
                var parent = await _parentStudentInterface.GetParent(assignedStudent.Student?.StudentId ?? 0);
                var parentFullName = $"{parent?.FirstName ?? ""} {parent?.LastName ?? ""}".Trim();
                var parentContactNumber = parent?.PhoneNumber ?? "No Contact Info";

                // Prepare response
                var mappedData = new
                {
                    allocationId = assignedStudent.AllocationId,
                    studentId = assignedStudent.StudentId,
                    studentCode = $"{assignedStudent.Student?.StudentCodePrefix ?? ""}{assignedStudent.Student?.StudentCodeNumber ?? ""}".Trim(),
                    admissionNumber = $"{assignedStudent.Student?.AdmissionPrefix ?? ""} {assignedStudent.Student?.AdmissionNumber ?? ""}".Trim(),
                    studentName = $"{assignedStudent.Student?.FirstName ?? ""} {assignedStudent.Student?.LastName ?? ""}".Trim(),
                    className = assignedStudent.Student?.Class?.Name ?? "No Class",
                    divisionName = assignedStudent.Student?.Division?.Name ?? "No Division",
                    classTeacherName = teacherFullName,
                    classTeacherContactNumber = teacherContactNumber,
                    parentName = parentFullName,
                    parentContactNumber = parentContactNumber,
                    AssignedpickuppointId = assignedStudent.BoardingPoint.BoardingPointId,
                    PickuppointName = assignedStudent.BoardingPoint.BoardingPointName,
                    busrouteId = assignedStudent.BusRoutes.RouteId,
                    busRoute = assignedStudent.BusRoutes?.RouteName ?? "No Route Assigned",
                    busRouteNumber = assignedStudent.BusRoutes?.RouteNo ?? "No Route Number"
                };

                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("get-student-transport-details/{studentId:int}/{allocationId:int}")]
        public async Task<IActionResult> GetStudentTransport([FromRoute] int studentId, [FromRoute] int allocationId)
        {

            try
            {
                var result = await _studentTransportAllocation.GetStudentTransportDetails(studentId, allocationId);
                var classTeacher = await _classTeacher.GetClassTeacher(result.Student?.ClassId ?? 0, result.Student?.DivisionId ?? 0);
                var teacherFullName = $"{classTeacher?.FirstName ?? ""} {classTeacher?.LastName ?? ""}".Trim();
                var teacherContactNumber = classTeacher?.PhoneNumber ?? "No Contact Info";

                // Retrieve parent details with null check
                var parent = await _parentStudentInterface.GetLoginParent(result.Student?.StudentId ?? 0);
                var parentFullName = $"{parent?.FirstName ?? ""} {parent?.LastName ?? ""}".Trim();
                var parentContactNumber = parent?.PhoneNumber ?? "No Contact Info";
                var studentfullname = string.Join("", new[]
                {
                    result.Student?.FirstName,
                    result.Student?.MiddelName,
                    result.Student?.LastName,
                }.Where(name => !string.IsNullOrWhiteSpace(name)));
                var mappedData = new
                {
                    allocationId = result.AllocationId,
                    studentId = result.StudentId,
                    studentCode = $"{result.Student?.StudentCodePrefix ?? ""}{result.Student?.StudentCodeNumber ?? ""}".Trim(),
                    admissionNumber = $"{result.Student?.AdmissionPrefix ?? ""} {result.Student?.AdmissionNumber ?? ""}".Trim(),
                    studentName = studentfullname,
                    className = result.Student?.Class?.Name ?? "No Class",
                    divisionName = result.Student?.Division?.Name ?? "No Division",
                    classTeacherName = teacherFullName,
                    classTeacherContactNumber = teacherContactNumber,
                    parentName = parentFullName,
                    parentContactNumber = parentContactNumber,
                    busRoute = result.Student?.StudentTransportAllocations?.BusRoutes?.RouteName ?? "No Route Assigned",
                    busRouteNumber = result.Student?.StudentTransportAllocations?.BusRoutes?.RouteNo ?? "No Route Number"
                };
                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }

        [HttpPut("update-student-transportation/{AllocationId:int}")]
        public async Task<IActionResult> AssignStudentToBus([FromRoute] int AllocationId, [FromBody] UpdateStudentTransportationDto assignStudentToTransportation)
        {

            if (assignStudentToTransportation == null)
                return BadRequest(new { message = "Invalid input data" });

            var convertedAssignDto = assignStudentToTransportation.ToUpdateStudentTransport();

            try
            {
                // Attempt to assign the student to a bus
                var assignedStudent = await _studentTransportAllocation.UpdateStudentTransportAllocationAsync(
                    AllocationId,
                    convertedAssignDto,
                    assignStudentToTransportation.RFIDNumber,
                    assignStudentToTransportation.SchoolId
                );

                if (assignedStudent == null)
                    return BadRequest(new { message = "Verify that student information is correct or student is already assigned to a bus or the passing fields are correct" });

                // Retrieve class teacher details with null check
                var classTeacher = await _classTeacher.GetClassTeacher(assignedStudent.Student?.ClassId ?? 0, assignedStudent.Student?.DivisionId ?? 0);
                var teacherFullName = $"{classTeacher?.FirstName ?? ""} {classTeacher?.LastName ?? ""}".Trim();
                var teacherContactNumber = classTeacher?.PhoneNumber ?? "No Contact Info";

                // Retrieve parent details with null check
                var parent = await _parentStudentInterface.GetParent(assignedStudent.Student?.StudentId ?? 0);
                var parentFullName = $"{parent?.FirstName ?? ""} {parent?.LastName ?? ""}".Trim();
                var parentContactNumber = parent?.PhoneNumber ?? "No Contact Info";

                // Prepare mapped data with null-safe values for each property
                var mappedData = new
                {
                    allocationId = assignedStudent.AllocationId,
                    studentId = assignedStudent.StudentId,
                    studentCode = $"{assignedStudent.Student?.StudentCodePrefix ?? ""}{assignedStudent.Student?.StudentCodeNumber ?? ""}".Trim(),
                    admissionNumber = $"{assignedStudent.Student?.AdmissionPrefix ?? ""} {assignedStudent.Student?.AdmissionNumber ?? ""}".Trim(),
                    studentName = $"{assignedStudent.Student?.FirstName ?? ""} {assignedStudent.Student?.LastName ?? ""}".Trim(),
                    className = assignedStudent.Student?.Class?.Name ?? "No Class",
                    divisionName = assignedStudent.Student?.Division?.Name ?? "No Division",
                    classTeacherName = teacherFullName,
                    classTeacherContactNumber = teacherContactNumber,
                    parentName = parentFullName,
                    parentContactNumber = parentContactNumber,
                    pickuppointId = assignedStudent.Student?.StudentTransportAllocations?.BoardingPoint?.BoardingPointId,
                    pickuppointName = assignedStudent.Student?.StudentTransportAllocations?.BoardingPoint?.BoardingPointName,
                    busrouteId = assignedStudent.Student?.StudentTransportAllocations?.BusRoutes?.RouteId,
                    busRoute = assignedStudent.Student?.StudentTransportAllocations?.BusRoutes?.RouteName ?? "No Route Assigned",
                    busRouteNumber = assignedStudent.Student?.StudentTransportAllocations?.BusRoutes?.RouteNo ?? "No Route Number"
                };
                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("get-student-transportation-details/{studentId:int}")]
        public async Task<IActionResult> GetStudentTransportByStudentId([FromRoute] int studentId)
        {
            try
            {
                var result = await _studentTransportAllocation.GetStudentTransportDetailsByStudentId(studentId);
                if (result == null)
                    return NotFound(new { message = "Transport details not found for the student." });

                var classTeacher = await _classTeacher.GetClassTeacher(result.Student?.ClassId ?? 0, result.Student?.DivisionId ?? 0);
                var teacherFullName = $"{classTeacher?.FirstName ?? ""} {classTeacher?.LastName ?? ""}".Trim();
                var teacherContactNumber = classTeacher?.PhoneNumber ?? "No Contact Info";

                var parent = await _parentStudentInterface.GetParent(result.Student?.StudentId ?? 0);
                var parentFullName = $"{parent?.FirstName ?? ""} {parent?.LastName ?? ""}".Trim();
                var parentContactNumber = parent?.PhoneNumber ?? "No Contact Info";

                var mappedData = new
                {
                    allocationId = result.AllocationId,
                    studentId = result.StudentId,
                    studentCode = $"{result.Student?.StudentCodePrefix ?? ""}{result.Student?.StudentCodeNumber ?? ""}".Trim(),
                    admissionNumber = $"{result.Student?.AdmissionPrefix ?? ""} {result.Student?.AdmissionNumber ?? ""}".Trim(),
                    studentName = $"{result.Student?.FirstName ?? ""} {result.Student?.LastName ?? ""}".Trim(),
                    className = result.Student?.Class?.Name ?? "No Class",
                    divisionName = result.Student?.Division?.Name ?? "No Division",
                    classTeacherName = teacherFullName,
                    classTeacherContactNumber = teacherContactNumber,
                    parentName = parentFullName,
                    parentContactNumber = parentContactNumber,
                    busRoute = result.BusRoutes?.RouteName ?? "No Route Assigned",
                    busRouteNumber = result.BusRoutes?.RouteNo ?? "No Route Number",
                    BoardingPoint = result.BoardingPoint?.BoardingPointName,
                    BoardingPointCoordinates = result.BoardingPoint?.Coordinates,

                };

                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpDelete("delete-student-transport/{allocationId:int}")]
        public async Task<IActionResult> DeleteStudentTransport([FromRoute] int allocationId)
        {


            try
            {
                var result = await _studentTransportAllocation.DeleteStudentTransportAllocationAsync(allocationId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }

        [HttpGet("filter-student-transport-allocation")]
        public async Task<IActionResult> FilterStudentTransportAllocation([FromQuery] StudentTransportAllocationFilterDto searchDto)
        {
            // Validate the model state
            if (!ModelState.IsValid)
                return BadRequest(new { message = ModelState });

            // Validate SchoolId
            if (searchDto.SchoolId <= 0)
                return BadRequest(new { message = "Invalid school details" });

            // Retrieve allocations
            var allocations = await _studentTransportAllocation.SearchAllocationsAsync(searchDto);
            if (allocations == null || !allocations.Any())
                return NotFound(new { message = "No allocations found matching the criteria" });

            // Initialize the list to hold allocated student data
            var allocatedStudents = new List<GetStudentTransportationDto>();

            foreach (var assignedStudent in allocations)
            {
                // Retrieve class teacher details
                var classTeacher = await _classTeacher.GetClassTeacher(assignedStudent.ClassId, assignedStudent.DivisionId);
                var teacherFullName = $"{classTeacher?.FirstName} {classTeacher?.LastName}".Trim();
                var teacherContactNumber = classTeacher?.PhoneNumber ?? "No Contact Info";

                // Retrieve parent details
                var parent = await _parentStudentInterface.GetParent(assignedStudent.StudentId);
                var parentFullName = $"{parent?.FirstName} {parent?.LastName}".Trim();
                var parentContactNumber = parent?.PhoneNumber ?? "No Contact Info";


                // Mapping the allocation data
                var mappedData = new GetStudentTransportationDto
                {
                    StudentId = assignedStudent.StudentId,
                    StudentCodePrefix = assignedStudent.StudentCodePrefix ?? "",
                    StudentCodeNumber = assignedStudent.StudentCodeNumber ?? "",
                    AdmissionNumber = $"{assignedStudent.AdmissionPrefix} {assignedStudent.AdmissionNumber}".Trim(),
                    StudentName = $"{assignedStudent.FirstName} {assignedStudent.LastName}".Trim(),
                    ClassName = assignedStudent.Class?.Name ?? "No Class",
                    DivisionName = assignedStudent.Division?.Name ?? "No Division",
                    ClassTeacherName = teacherFullName,
                    ClassTeacherContactNumber = teacherContactNumber,
                    ParentName = parentFullName,
                    ParentContactNumber = parentContactNumber,
                    BusRoute = assignedStudent.StudentTransportAllocations?.BusRoutes?.RouteName ?? "No Route Assigned",
                    BusRouteNumber = assignedStudent.StudentTransportAllocations?.BusRoutes?.RouteNo ?? "No Route Number"
                };

                allocatedStudents.Add(mappedData);
            }

            return Ok(allocatedStudents);
        }

        [HttpGet("get-student-transport-details/{schoolId:int}")]
        public async Task<IActionResult> GetStudentTransportDetails([FromRoute] int schoolId)
        {
            var studentsWithTransport = await _context.Students
                .Where(s => s.SchoolId == schoolId && s.IsBusFacilityEnabled && !s.IsDeleted)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Include(s => s.ParentStudents!.Where(ps => ps.Parent != null))
                    .ThenInclude(ps => ps.Parent)
                .Include(s => s.studentRFIDs)
                .Include(s => s.School)
                .GroupJoin(
                    _context.StudentTransportAllocations
                        .Include(sta => sta.BusRoutes)
                            .ThenInclude(br => br.RouteBoardingPoints!)
                                .ThenInclude(bp => bp.BoardingPoint),
                    s => s.StudentId,
                    sta => sta.StudentId,
                    (student, transportAllocations) => new StudentTransportDetailsDTO
                    {
                        AllocationId = transportAllocations
                            .Select(sta => sta.AllocationId.ToString())
                            .FirstOrDefault() ?? "Not yet assigned",
                        StudentId = student.StudentId,
                        StudentName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim(),
                        StudentImageName = student.ProfileImageName,
                        StudentClass = student.Class.Name,
                        StudentDivision = student.Division.Name,
                        StudentAdmission = $"{student.AdmissionPrefix ?? ""} {student.AdmissionNumber ?? ""}".Trim(),
                        Gender = student.Gender.ToString(),
                        ParentName = student.ParentStudents!
                            .Where(ps => ps.Parent != null && ps.Parent.isParentLoginRequired == true)
                            .Select(ps => $"{ps.Parent.FirstName} {ps.Parent.LastName}")
                            .FirstOrDefault(),

                        ParentMobile = student.ParentStudents!
                            .Where(ps => ps.Parent != null && ps.Parent.isParentLoginRequired == true)
                            .Select(ps => ps.Parent.PhoneNumber)
                            .FirstOrDefault(),
                        StudentRFIDNumber = student.studentRFIDs!
                            .Select(rfid => rfid.StudentRFIDNumber)
                            .FirstOrDefault(),
                        RFIDStatus = student.studentRFIDs!
                            .SelectMany(rfid => rfid.DeviceAssignedRFIDs)
                            .Select(d => d.DeviceRFIDStatus)
                            .FirstOrDefault(),
                        TransportDetails = transportAllocations
                            .Select(sta => new TransportInfoDTO
                            {
                                RequestedPickupPoint = student.RequestedPickupPoint,
                                PickupPointId = sta.BoardingPointId,
                                RouteId = sta.BusRoutes.RouteId,
                                VehicleId = sta.BusRoutes.VehicleId,
                                VehicleNumber = sta.BusRoutes.VehicleManagement.vehicleNumber,
                                PickupPointName = sta.BoardingPoint.BoardingPointName,
                                RouteName = sta.BusRoutes.RouteName,
                                Status = sta.IsActive ? "Active" : "Inactive",
                                SchoolLatitude = student.School.Latitude,
                                SchoolLongitude = student.School.Longitude
                            })
                            .FirstOrDefault() ?? new TransportInfoDTO
                            {
                                RequestedPickupPoint = student.RequestedPickupPoint,
                                PickupPointId = null,
                                RouteId = null,
                                VehicleId = null,
                                PickupPointName = null,
                                RouteName = null,
                                Status = null,
                                SchoolLatitude = student.School.Latitude,
                                SchoolLongitude = student.School.Longitude
                            }
                    })
                .ToListAsync();

            return Ok(studentsWithTransport);
        }

        [HttpGet("get-student-bus-transport-details/{schoolId:int}/{vehicleId:int}")]
        public async Task<IActionResult> GetStudentTransportDetailsByVehicle([FromRoute] int schoolId, [FromRoute] int vehicleId)
        {
            var studentsWithTransport = await _context.Students
                .Where(s => s.SchoolId == schoolId && s.IsBusFacilityEnabled && !s.IsDeleted)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Include(s => s.ParentStudents!.Where(ps => ps.Parent != null))
                    .ThenInclude(ps => ps.Parent)
                .Include(s => s.studentRFIDs)
                .Include(s => s.School)
                .GroupJoin(
                    _context.StudentTransportAllocations
                        .Include(sta => sta.BusRoutes)
                            .ThenInclude(br => br.RouteBoardingPoints!)
                                .ThenInclude(bp => bp.BoardingPoint),
                    s => s.StudentId,
                    sta => sta.StudentId,
                    (student, transportAllocations) => new StudentTransportDetailsDTO
                    {
                        AllocationId = transportAllocations
                            .Select(sta => sta.AllocationId.ToString())
                            .FirstOrDefault() ?? "Not yet assigned",
                        StudentId = student.StudentId,
                        StudentName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim(),
                        StudentImageName = student.ProfileImageName,
                        StudentClass = student.Class.Name,
                        StudentDivision = student.Division.Name,
                        StudentAdmission = $"{student.AdmissionPrefix ?? ""} {student.AdmissionNumber ?? ""}".Trim(),
                        Gender = student.Gender.ToString(),
                        ParentName = student.ParentStudents!
                            .Where(ps => ps.Parent != null && ps.Parent.isParentLoginRequired == true)
                            .Select(ps => $"{ps.Parent.FirstName} {ps.Parent.LastName}")
                            .FirstOrDefault(),
                        ParentMobile = student.ParentStudents!
                            .Where(ps => ps.Parent != null && ps.Parent.isParentLoginRequired == true)
                            .Select(ps => ps.Parent.PhoneNumber)
                            .FirstOrDefault(),
                        StudentRFIDNumber = student.studentRFIDs!
                            .Select(rfid => rfid.StudentRFIDNumber)
                            .FirstOrDefault(),
                        RFIDStatus = student.studentRFIDs!
                            .SelectMany(rfid => rfid.DeviceAssignedRFIDs)
                            .Select(d => d.DeviceRFIDStatus)
                            .FirstOrDefault(),
                        TransportDetails = transportAllocations
                            .Select(sta => new TransportInfoDTO
                            {
                                RequestedPickupPoint = student.RequestedPickupPoint,
                                PickupPointId = sta.BoardingPointId,
                                RouteId = sta.BusRoutes.RouteId,
                                VehicleId = sta.BusRoutes.VehicleId,
                                VehicleNumber = sta.BusRoutes.VehicleManagement.vehicleNumber,
                                PickupPointName = sta.BoardingPoint.BoardingPointName,
                                RouteName = sta.BusRoutes.RouteName,
                                Status = sta.IsActive ? "Active" : "Inactive",
                                SchoolLatitude = student.School.Latitude,
                                SchoolLongitude = student.School.Longitude
                            })
                            .FirstOrDefault() ?? new TransportInfoDTO
                            {
                                RequestedPickupPoint = student.RequestedPickupPoint,
                                PickupPointId = null,
                                RouteId = null,
                                VehicleId = null,
                                PickupPointName = null,
                                RouteName = null,
                                Status = null,
                                SchoolLatitude = student.School.Latitude,
                                SchoolLongitude = student.School.Longitude
                            }
                    })
                .ToListAsync();

            // ✅ Now filter in memory
            var filteredResult = studentsWithTransport
                .Where(dto => dto.TransportDetails.VehicleId == vehicleId)
                .ToList();

            return Ok(filteredResult);
        }




        [HttpGet("route/{boardingPointId}")]
        public async Task<IActionResult> GetRouteByBoardingPointId(int boardingPointId)
        {

            var route = await _studentTransportAllocation.GetRouteByBoardingPointIdAsync(boardingPointId);
            if (route == null)
                return NotFound(new { Message = "Route not found for the given BoardingPointId" });

            return Ok(route);
        }

        [HttpGet("Get-pickuppoint-by-routeId/{routeId}")]
        public async Task<IActionResult> GetpickuppointIdAsync(int routeId)
        {


            var pick = await _studentTransportAllocation.GetpickuppointIdAsync(routeId);
            if (pick == null)
                return NotFound(new { Message = "Pickuppoint not found for the given routeId" });

            return Ok(pick);
        }
    }

}



