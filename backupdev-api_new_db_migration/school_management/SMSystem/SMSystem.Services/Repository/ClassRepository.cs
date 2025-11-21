using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Mappers;
using SMSystem.Services.Interfaces;
using System.Drawing;
using OfficeOpenXml.DataValidation;
using Microsoft.AspNetCore.Http;


namespace SMSystem.Services.Repository
{
    public class ClassRepository : ClassInterface
    {
        /*This code is used to set up dependency injection:

          1. Dependency Injection: The constructor takes an ApplicationDbContext object as a parameter. This allows an instance of ClassRepository to be created with a specific ApplicationDbContext provided by the dependency injection (DI) framework or by manual instantiation.

          2.Encapsulation: By making _context private and readonly, the class ensures that the database context is only accessible within the class and cannot be changed after initialization. This is a good practice for maintaining the integrity of the class's state.

          3.Context Initialization: The ClassRepository class can now use _context to interact with the database. This typically involves querying, adding, updating, and deleting records. 
         */



        private readonly ApplicationDbContext _context;

        // Constructor
        public ClassRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<Class> CreateClassAsync(Class _class)
        {
            School? school = await _context.Schools.FindAsync(_class.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            // Check if the class with the same name already exists for the same school
            var classExists = await _context.Classes
                .AnyAsync(c => c.Name == _class.Name && c.SchoolId == _class.SchoolId);


            if (classExists)
            {
                // Throw a KeyNotFoundException with a custom message
                throw new KeyNotFoundException($"Class '{_class.Name}' already exists for this school.");
            }

            await _context.Classes.AddAsync(_class);
            await _context.SaveChangesAsync();
            return _class;
        }

        public async Task<(string? result, bool isError)> DeleteClassAsync(int id)
        {
            var cls = await _context.Classes
                .Include(c => c.Students)
                .Include(c => c.ClassAndSubjects)
                    .ThenInclude(s => s.Subject)
                .Include(c => c.Divisions)
                .FirstOrDefaultAsync(c => c.ClassId == id);

            if (cls is null)
            {
                return ("Class not found.", true);
            }

            // Safely check for related data
            var hasRelatedData = (cls.Students?.Any() ?? true)
                              || (cls.ClassAndSubjects?.Any() ?? true)
                              || (cls.Divisions?.Any() ?? true);

            if (hasRelatedData)
            {
                return ("Cannot delete the class because it is linked with either students, subjects, divisions,classteacher or other data. Please remove the related data before deleting the class.", true);
            }

            _context.Classes.Remove(cls);
            await _context.SaveChangesAsync();

            return ("Class deleted successfully.", false);
        }

        public async Task<List<Class>> GetAllAsync(int schoolId)
        {

            return await _context.Classes

                                .Include(c => c.Divisions!)
                                .Include(c => c.Assignteachers!)
                                    .ThenInclude(at => at.teacher)
                                    .Include(c => c.Academicclasses) // Include the relation
                                                .ThenInclude(ac => ac.AcademicsStage)
                                .Where(c => c.SchoolId == schoolId&&c.Name != "N/A")
                                .ToListAsync();

        }

        public async Task<Class?> GetClassByIdAsync(int id)
        {
            var cls = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<Class?> UpdateClassAsync(int id, Class _class)
        {
            School? school = await _context.Schools.FindAsync(_class.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            var cls = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == id);
            if (cls is null) return null;
            // Check if a class with the new name already exists and is not the current class
            var existingClass = await _context.Classes
                .AnyAsync(c => c.Name == _class.Name && c.ClassId != id);

            // If such a class exists, throw an exception
            if (existingClass)
            {
                throw new KeyNotFoundException("A class with this name already exists.");
            }
            cls.Name = _class.Name;

            await _context.SaveChangesAsync();

            return cls;

        }

        public async Task<string> AddSubjectToClassAsync(int classId, AddSubjectToClassDto subjects)
        {
            try
            {
                var classes = await _context.Classes.FindAsync(classId);
                if (classes == null)
                    throw new Exception("Class details not found");

                var subjectIds = subjects.SubjectId;
                var existingSubjects = await _context.Subject
                    .Where(s => subjectIds.Contains(s.SubjectId))
                    .ToListAsync();

                if (!existingSubjects.Any())
                    throw new Exception("No valid subject details found");

                var existingMappings = await _context.ClassAndSubjects
                    .Where(cs => cs.ClassId == classId && subjectIds.Contains(cs.SubjectId))
                    .Select(cs => cs.SubjectId)
                    .ToListAsync();

                var invalidSubjectIds = subjects.SubjectId.Except(existingSubjects.Select(s => s.SubjectId)).ToList();
                if (invalidSubjectIds.Count > 0)
                    throw new Exception($"Invalid subject IDs: {string.Join(", ", invalidSubjectIds)}");


                var newSubjectIds = subjectIds.Except(existingMappings).ToList();
                if (!newSubjectIds.Any())
                    throw new Exception("All provided subjects are already assigned to the class");


                var newMappings = newSubjectIds.Select(subjectId => new ClassAndSubject
                {
                    ClassId = classId,
                    SubjectId = subjectId
                }).ToList();

                await _context.ClassAndSubjects.AddRangeAsync(newMappings);
                await _context.SaveChangesAsync();

                return $"Subjects successfully added to class.";
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return ex.InnerException?.Message ?? ex.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public async Task<GetSubjectInClassDto> ListSubjectInClassAsync(int classId, int schoolId)
        {
            var classes = await _context.Classes.FindAsync(classId);
            if (classes == null) throw new Exception("Class details not found");

            var existingData = await _context.TeacherAllocations
                                .Include(cs => cs.Class)
                                .Include(cs => cs.Subject)
                                .Where(cs => cs.Class.SchoolId == schoolId && cs.ClassId == classId)
                                .ToListAsync();
            var response = new GetSubjectInClassDto
            {
                ClassId = classId,
                ClassName = classes.Name,
                Subjects = existingData.Select(cs => new ClassSubjectDto
                {
                    SubjectId = cs.Subject!.SubjectId,
                    Name = cs.Subject.Name,
                    SubjectTypeName =  cs.Subject.SubjectType.ToString()

                }).ToList()
            };

            return response;

        }

        public async Task<TeacherClass> AssignTeacherToClass(AssignTeacherToClass assignTeacherToClass)
        {
            var existingClass = await _context.Classes.FindAsync(assignTeacherToClass.ClassId);
            if (existingClass == null) throw new Exception("Class Details not found");

            var existingDivision = await _context.Divisions.FindAsync(assignTeacherToClass.DivisionId);
            if (existingDivision == null) throw new Exception("Division Details not found");

            var existingTeacher = await _context.Teacher.FindAsync(assignTeacherToClass.TeacherId);
            if (existingTeacher == null) throw new Exception("Teacher Details not found");


            var existingAssignment = await _context.TeacherClasses
                .FirstOrDefaultAsync(tc => tc.TeacherId == existingTeacher.Id && tc.ClassId == existingClass.ClassId && tc.DivisionId == existingDivision.DivisionId);

            if (existingAssignment != null) throw new Exception("Teacher already assigned to this class");

            var newAssignment = new TeacherClass
            {
                ClassId = existingClass.ClassId,
                DivisionId = existingDivision.DivisionId,
                TeacherId = existingTeacher.Id
            };

            await _context.TeacherClasses.AddAsync(newAssignment);

            await _context.SaveChangesAsync();

            var result = await _context.TeacherClasses
                .Include(tc => tc.Class)
                .Include(tc => tc.Teacher)
                .Include(tc => tc.Division)
                .FirstOrDefaultAsync(tc => tc.Id == newAssignment.Id);

            if (result == null)
            {
                throw new Exception("Failed to retrieve the newly assigned teacher class.");
            }

            return result;

        }

        public async Task<List<TeacherClass>?> TeacherClasses(string teacherId)
        {
            var teacherClasse = await _context.TeacherClasses
                .Include(ta => ta.Class)
                 .Include(ta => ta.Division)
                 .Include(ta => ta.Teacher)
                .Where(ta => ta.TeacherId == teacherId).ToListAsync();

            if (teacherClasse == null || !teacherClasse.Any()) return null;
            return teacherClasse;
        }

        // ============================================================================ Class API Version Two =================================================================================
        public async Task<Class?> AddClassVersionTwoAsync(AddClassWithDivisionsDto classDto)
        {
            if (classDto == null)
                throw new ArgumentNullException(nameof(classDto));

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Validate school existence
                var school = await _context.Schools
                    .FirstOrDefaultAsync(s => s.Id == classDto.SchoolId);
                if (school == null)
                    throw new KeyNotFoundException("School not found");

                // Check for existing division with same room number globally
                if (!string.IsNullOrWhiteSpace(classDto.RoomNumber))
                {
                    var duplicateRoom = await _context.Divisions
                        .AnyAsync(d => d.RoomNumber!.ToLower() == classDto.RoomNumber.ToLower());
                    if (duplicateRoom)
                        throw new InvalidOperationException($"A division with room number '{classDto.RoomNumber}' already exists.");
                }

                // Check for existing class with the same name in the same school
                var existingClass = await _context.Classes
                    .Include(c => c.Divisions!)
                    .Include(c => c.Assignteachers!)
                        .ThenInclude(at => at.teacher)
                    .FirstOrDefaultAsync(c => c.Name == classDto.ClassName && c.SchoolId == classDto.SchoolId);

                if (existingClass != null)
                {    
                    // Check for duplicate division name in existing class
                    var duplicateDivision = existingClass.Divisions
                        .Any(d => d.Name.Equals(classDto.DivisionName, StringComparison.OrdinalIgnoreCase));

                    if (duplicateDivision)
                        throw new KeyNotFoundException("A division with the same name already exists in this class.");
                    
                    // Add a new division to the existing class
                    var newDivision = new Division
                    {
                        Name = classDto.DivisionName,
                        Location = classDto.Location,
                        RoomNumber = classDto.RoomNumber,
                        Capacity = classDto.Capacity,
                        ClassId = existingClass.ClassId
                    };

                    _context.Divisions.Add(newDivision);
                    await _context.SaveChangesAsync();
                    
                    // Assign teacher if provided
                    if (!string.IsNullOrWhiteSpace(classDto.TeacherId))
                    {
                        var teacher = await _context.Users.FirstOrDefaultAsync(t => t.Id == classDto.TeacherId);
                        if (teacher == null)
                            throw new KeyNotFoundException("Teacher not found");

                        _context.Assignteachers.Add(new AssignTeacher
                        {
                            class_id = existingClass.ClassId,
                            div_id = newDivision.DivisionId,
                            teacher_id = teacher.Id,
                            SchoolId = school.Id
                        });
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return await _context.Classes
                        .Include(c => c.Divisions)
                        .Include(c => c.Assignteachers!)
                            .ThenInclude(at => at.teacher)
                        .FirstOrDefaultAsync(c => c.ClassId == existingClass.ClassId && c.SchoolId == existingClass.SchoolId);
                }

                // Create and save the new class
                var newClass = new Class
                {
                    Name = classDto.ClassName,
                    Stream = classDto.Stream ?? string.Empty,
                    SchoolId = school.Id
                };
                _context.Classes.Add(newClass);
                await _context.SaveChangesAsync(); // Save to get ClassId for the division

                // Create and save the new division
                var division = new Division
                {
                    Name = classDto.DivisionName,
                    Location = classDto.Location,
                    RoomNumber = classDto.RoomNumber,
                    Capacity = classDto.Capacity,
                    ClassId = newClass.ClassId
                };
                _context.Divisions.Add(division);
                await _context.SaveChangesAsync();
                
                // Assign teacher if provided
                if (!string.IsNullOrWhiteSpace(classDto.TeacherId))
                {
                    var teacher = await _context.Teacher.FirstOrDefaultAsync(t => t.Id == classDto.TeacherId);
                    if (teacher == null)
                        throw new KeyNotFoundException("Teacher not found");

                    _context.Assignteachers.Add(new AssignTeacher
                    {
                        class_id = newClass.ClassId,
                        div_id = division.DivisionId,
                        teacher_id = teacher.Id,
                        SchoolId = school.Id
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Return the created class with related data
                return await _context.Classes
                    .Include(c => c.Divisions)
                    .Include(c => c.Assignteachers!)
                        .ThenInclude(at => at.teacher)
                    .FirstOrDefaultAsync(c => c.ClassId == newClass.ClassId);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException($"Failed to add class with divisions: {ex.Message}", ex);
            }
        }



        public async Task<List<GetClassWithDivision>?> GetAllClassVersionTwoAsync(int schoolId)
        {    // Define your custom order mapping
            var classOrder = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        { "PreKG", 0 },
        { "LKG", 1 },
        { "UKG", 2 },
        { "1", 3 }, { "1st", 3 }, { "1st Standard", 3 },
        { "2", 4 }, { "2nd", 4 },
        { "3", 5 }, { "3rd", 5 },
        { "4", 6 },
        { "5", 7 },
        { "6", 8 },
        { "7", 9 },
        { "8", 10 },
        { "9", 11 },
        { "10", 12 },
        { "11", 13 },
        { "12", 14 }
    };

            var Classes = await _context.Classes
                                         .Include(at => at.Assignteachers!)
                                            .ThenInclude(t => t.teacher)
                                        .Include(c => c.Divisions!)
                                        .ThenInclude(d => d.ClassAccessories!)
                                            .ThenInclude(ca => ca.Accessory!)
                                            .Include(c => c.Academicclasses) // Include the relation
                                                .ThenInclude(ac => ac.AcademicsStage)
                                        .Where(c => c.SchoolId == schoolId&&c.Name!= "N/A")
                                        .ToListAsync();

            if (Classes == null) return null;

            //var response = Classes.Select(c => c.ToGetClassWithDivision());
            var response = Classes
      .OrderBy(c => classOrder.TryGetValue(c.Name ?? "", out var order) ? order : int.MaxValue)
      .Select(c => c.ToGetClassWithDivision())
      .ToList();


            return response.ToList();
        }

        public async Task<Class?> GetClassDetailsVersionTwoAsync(int classId)
        {
            var existingClass = await _context.Classes
                                                .Include(at => at.Assignteachers!)
                                                    .ThenInclude(t => t.teacher)
                                                .Include(c => c.Divisions!)
                                                .ThenInclude(d => d.ClassAccessories!)
                                                    .ThenInclude(ca => ca.Accessory!)
                                                .FirstOrDefaultAsync(c => c.ClassId == classId);

            if (existingClass == null) return null;

            return existingClass;
        }

        public async Task<Class?> GetClassDivisionDetailsAsync(int classId, int divisionId)
        {
            var existingClass = await _context.Classes
                .Include(c => c.Divisions!
                    .Where(d => d.DivisionId == divisionId))
                    .ThenInclude(d => d.ClassAccessories!)
                        .ThenInclude(ca => ca.Accessory)
                .Include(c => c.Divisions!
                    .Where(d => d.DivisionId == divisionId))
                    .ThenInclude(d => d.Assignteachers!)
                        .ThenInclude(at => at.teacher)
                .FirstOrDefaultAsync(c => c.ClassId == classId);

            return existingClass;
        }


        public async Task<Class?> UpdateClassVersionTwoAsync(int schoolId, UpdateClassWithDivisionsDto classDto)
        {
            // Start a transaction
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Validate school
                var school = await _context.Schools.FindAsync(schoolId);
                if (school is null)
                    throw new Exception("School detail not found");

                // Validate class existence
                var existingClass = await _context.Classes
                    .Include(c => c.Divisions)
                    .FirstOrDefaultAsync(c => c.ClassId == classDto.ClassId);
                if (existingClass == null)
                    throw new Exception($"Class with ID {classDto.ClassId} not found.");

                var isDuplicateClassName = await _context.Classes
           .AnyAsync(c => c.SchoolId == schoolId &&
                          c.ClassId != classDto.ClassId &&
                          c.Name.ToLower() == classDto.ClassName.ToLower());
                if (isDuplicateClassName)
                    throw new Exception($"Class name '{classDto.ClassName}' already exists for another class.");

                // Validate division
                var existingDivision = await _context.Divisions
                    .FirstOrDefaultAsync(d => d.DivisionId == classDto.DivisionId);
                if (existingDivision == null)
                    throw new Exception($"Division with ID {classDto.DivisionId} not found.");

                // Check duplicate division name
                var isDuplicateDivisionName = await _context.Divisions
                    .AnyAsync(d => d.ClassId == classDto.ClassId &&
                                   d.Name!.ToLower() == classDto.DivisionName.ToLower() &&
                                   d.DivisionId != classDto.DivisionId);

                if (isDuplicateDivisionName)
                    throw new Exception($"Division with name '{classDto.DivisionName}' already exists in the selected class.");

                // Check duplicate room number
                if (!string.IsNullOrWhiteSpace(classDto.RoomNumber))
                {
                    var isDuplicateRoomNumber = await _context.Divisions
                        .AnyAsync(d => d.RoomNumber!.ToLower() == classDto.RoomNumber.ToLower() &&
                                       d.DivisionId != classDto.DivisionId);

                    if (isDuplicateRoomNumber)
                        throw new Exception($"Room number '{classDto.RoomNumber}' is already assigned to another division.");
                }

                // Update class details
                existingClass.Name = classDto.ClassName ?? existingClass.Name;
                existingClass.Stream = classDto.Stream ?? existingClass.Stream;

                // Update division details
                existingDivision.Name = classDto.DivisionName ?? existingDivision.Name;
                existingDivision.Location = classDto.Location ?? existingDivision.Location;
                existingDivision.Capacity = classDto.Capacity ?? existingDivision.Capacity;
                existingDivision.RoomNumber = classDto.RoomNumber ?? existingDivision.RoomNumber;

                // Handle teacher assignment
                var existingClassTeacher = await _context.Assignteachers
                    .SingleOrDefaultAsync(at => at.class_id == existingClass.ClassId && at.div_id == existingDivision.DivisionId);

                if (!string.IsNullOrWhiteSpace(classDto.TeacherId))
                {
                    // Validate teacher
                    var existingTeacher = await (
                        from userRole in _context.UserRoles
                        join role in _context.Roles on userRole.RoleId equals role.Id
                        join user in _context.Users on userRole.UserId equals user.Id
                        where user.Id == classDto.TeacherId &&
                              user.SchoolId == schoolId &&
                              !user.IsDeleted &&
                              user.Status == UserStatus.Active &&
                              role.NormalizedName == "TEACHER_ACADEMIC_ADMIN"
                        select user
                    ).FirstOrDefaultAsync();

                    if (existingTeacher == null)
                        throw new Exception($"Teacher with ID {classDto.TeacherId} not found or not a valid teacher.");

                    // Update or insert
                    if (existingClassTeacher != null)
                    {
                        existingClassTeacher.teacher_id = classDto.TeacherId;
                    }
                    else
                    {
                        var newTeacherAssignment = new AssignTeacher
                        {
                            class_id = existingClass.ClassId,
                            div_id = existingDivision.DivisionId,
                            teacher_id = classDto.TeacherId,
                            SchoolId = schoolId
                        };
                        await _context.Assignteachers.AddAsync(newTeacherAssignment);
                    }
                }
                else
                {
                    //  No TeacherId provided → remove existing teacher assignment
                    if (existingClassTeacher != null)
                    {
                        _context.Assignteachers.Remove(existingClassTeacher);
                    }
                }

                // Save changes and commit transaction
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return existingClass;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Failed to update class details: {ex.Message}", ex);
            }
        }

        public async Task<List<ClassAccessory>> GetDiivisonAccessoriesAsync(int classId, int divisionId)
        {
            var accessories = await _context.ClassAccessories
                                            .Where(ca => ca.ClassId == classId)
                                            .ToListAsync();
            return accessories;
        }

        public async Task<List<ClassAccessory>> AddAccessoriesToRoomAsync(int classId, int divisionId, AddAccessoryToRoomDto accessoryDto)
        {
            var classData = await _context.Classes.FindAsync(classId);
            if (classData is null) throw new Exception("Class not found");

            var divisoin = await _context.Divisions.FindAsync(divisionId);
            if (divisoin is null) throw new Exception("Division not found");

            var accessoryNames = accessoryDto.Accessories
                        .Select(a => a.AccessoryName)
                        .Distinct()
                        .ToList();

            // Fetch existing accessories from database
            var existingAccessories = await _context.Accessories
                .Where(a => accessoryNames.Contains(a.AccessoryName))
                .ToListAsync();

            // Prepare new accessories to add
            var newAccessories = accessoryDto.Accessories
                .Where(a => !existingAccessories.Any(ea => ea.AccessoryName == a.AccessoryName))
                .Select(a => new Accessory
                {
                    AccessoryName = a.AccessoryName,
                    UnitType = a.UnitType ?? "Item"
                })
                .ToList();

            // Add new accessories to database
            if (newAccessories.Any())
            {
                await _context.Accessories.AddRangeAsync(newAccessories);
                await _context.SaveChangesAsync();
                existingAccessories.AddRange(newAccessories); // Update the local collection
            }

            // Prepare and add class-accessory relationships
            var classAccessoriesData = accessoryDto.Accessories
                .Select(a => new ClassAccessory
                {
                    ClassId = classId,
                    DivisionId = divisionId,
                    AccessoryId = existingAccessories.First(ea => ea.AccessoryName == a.AccessoryName).AccessoryId,
                    Quantity = a.Quantity,
                    Accessory = existingAccessories.First(ea => ea.AccessoryName == a.AccessoryName)
                });

            await _context.ClassAccessories.AddRangeAsync(classAccessoriesData);
            await _context.SaveChangesAsync();
            var savedClassAccessories = await _context.ClassAccessories
      .Include(ca => ca.Accessory)
      .Where(ca => ca.ClassId == classId && ca.DivisionId == divisionId)
      .ToListAsync();

            return savedClassAccessories;
        }

        //public async Task<List<ClassAccessory>> UpdateAccessoriesToRoomAsync(int Id,  UpdateAccessoryOfRoomDto accessoryDto)
        //{
        //    var classData = await _context.Classes.FindAsync(classId);
        //    if (classData is null) throw new Exception("Class not found");

        //    var division = await _context.Divisions.FindAsync(divisionId);
        //    if (division is null) throw new Exception("Division not found");

        //    var accessoryNames = accessoryDto.Accessories
        //        .Select(a => a.AccessoryName)
        //        .Distinct()
        //        .ToList();

        //    // Fetch existing accessories from database
        //    var existingAccessories = await _context.Accessories
        //    .Where(a => accessoryNames.Contains(a.AccessoryName))
        //    .ToListAsync();

        //    // Prepare new accessories to add
        //    var newAccessories = accessoryDto.Accessories
        //    .Where(a => !existingAccessories.Any(ea => ea.AccessoryName == a.AccessoryName))
        //    .Select(a => new Accessory
        //    {
        //        AccessoryName = a.AccessoryName,
        //        UnitType = a.UnitType ?? "Item"
        //    })
        //    .ToList();

        //    // Add new accessories to database
        //    if (newAccessories.Any())
        //    {
        //        await _context.Accessories.AddRangeAsync(newAccessories);
        //        await _context.SaveChangesAsync();
        //        existingAccessories.AddRange(newAccessories); // Update the local collection
        //    }

        //    // Update or add class-accessory relationships
        //    foreach (var accessory in accessoryDto.Accessories)
        //    {
        //        var existingAccessory = existingAccessories.First(ea => ea.AccessoryName == accessory.AccessoryName);
        //        var classAccessory = await _context.ClassAccessories
        //                                            .Where(
        //                                                    ca => ca.ClassId == classId &&
        //                                                    ca.DivisionId == divisionId &&
        //                                                    ca.AccessoryId == existingAccessory.AccessoryId
        //                                                    )
        //                                            .ToListAsync();

        //        if (classAccessory != null)
        //        {
        //            _context.ClassAccessories.RemoveRange(classAccessory);
        //            await _context.SaveChangesAsync();
        //        }

        //        await _context.ClassAccessories.AddAsync(new ClassAccessory
        //        {    
        //            ClassId = classId,
        //            DivisionId = divisionId,
        //            AccessoryId = existingAccessory.AccessoryId,
        //            Quantity = accessory.Quantity
        //        });

        //    }

        //    await _context.SaveChangesAsync();

        //    return await _context.ClassAccessories
        //    .Where(ca => ca.ClassId == classId && ca.DivisionId == divisionId)
        //    .Include(ca => ca.Accessory)
        //    .ToListAsync();
        //}

        public async Task<ClassAccessory?> RemoveAccessoriesFromRoomAsync(int classId, int divisionId, int accessoryId)
        {
            var classAccessory = await _context.ClassAccessories
                                .FirstOrDefaultAsync(ca => ca.ClassId == classId && ca.DivisionId == divisionId && ca.ClassAccessoryId == accessoryId);

            if (classAccessory == null) return null;

            _context.ClassAccessories.Remove(classAccessory);
            await _context.SaveChangesAsync();

            return classAccessory;
        }


        public async Task<List<ClassAccessory>> GetAccessoriesInRoomAsync(int classId, int divisionId)
        {
            var accessories = await _context.ClassAccessories
                                            .Include(ca => ca.Accessory)
                                            .Where(ca => ca.ClassId == classId && ca.DivisionId == divisionId)
                                            .ToListAsync();
            return accessories;
        }

        // private classes

        private static async Task<T> ValidateEntityAsync<T>(DbSet<T> dbSet, object id, string entityName) where T : class
        {
            // Ensure ID is in the correct format for database query
            int intId = 0;
            if (typeof(T) == typeof(Division) && id is string strId && !int.TryParse(strId, out intId))
            {
                throw new Exception($"Invalid ID format for {entityName}. Expected an integer.");
            }

            var key = typeof(T) == typeof(Division) ? (object)intId : id;

            // Fetch the entity
            var entity = await dbSet.FindAsync(key);
            if (entity == null)
            {
                throw new Exception($"{entityName} with ID {id} not found.");
            }

            return entity;
        }
        public async Task<Accessory?> GetAccessoriesbyId(int Id)
        {
            var existingaccessory = await _context.Accessories
                .Include(ac => ac.ClassAccessories)
                    .ThenInclude(ca => ca.Class) // Ensure Class is included
                .Include(ac => ac.ClassAccessories)
                    .ThenInclude(ca => ca.Division) // Ensure Division is included
                .FirstOrDefaultAsync(ac => ac.AccessoryId == Id);

            return existingaccessory;
        }
        public async Task<Accessory?> UpdateAccessoryDetailsAsync(int accessoryId, string accessoryName, int quantity)
        {
            var accessory = await _context.Accessories
                .Include(a => a.ClassAccessories)
                .FirstOrDefaultAsync(a => a.AccessoryId == accessoryId);

            if (accessory == null)
                return null;

            // Update accessory name
            accessory.AccessoryName = accessoryName;

            // Update quantity for all associated class accessories
            foreach (var classAccessory in accessory.ClassAccessories)
            {
                classAccessory.Quantity = quantity;
            }

            await _context.SaveChangesAsync();
            return accessory;
        }
        public async Task<bool> DeleteAccessoryAsync(int accessoryId)
        {
            var accessory = await _context.Accessories
                .Include(a => a.ClassAccessories) // Include related ClassAccessories
                .FirstOrDefaultAsync(a => a.AccessoryId == accessoryId);

            if (accessory == null)
            {
                throw new KeyNotFoundException("provided accessoryId does not exist");
            }
    ; // Accessory not found

            // Remove all related ClassAccessory records
            _context.ClassAccessories.RemoveRange(accessory.ClassAccessories);

            // Remove the Accessory itself
            _context.Accessories.Remove(accessory);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<TeacherClassDivisionDTO>> GetClassesAndDivisionsByTeacherIdAsync(string teacherId)
        {
            return await _context.TeacherAllocations
                .Where(tc => tc.TeacherId == teacherId)
                .Include(tc => tc.Class)
                //.Include(tc => tc.Division) // Optional if you're only showing class info
                .GroupBy(tc => new { tc.ClassId, tc.Class.Name }) // Group by unique class
                .Select(g => new TeacherClassDivisionDTO
                {
                    ClassId = g.Key.ClassId,
                    ClassName = g.Key.Name
                })
                .ToListAsync();
        }

        public async Task<List<TeacherDivisionDTO>> GetDivisionsByTeacherAndClassAsync(string teacherId, int classId)
        {
            return await _context.TeacherAllocations
                .Where(tc => tc.TeacherId == teacherId && tc.ClassId == classId)
                .Include(tc => tc.Division)
                .GroupBy(tc => new { tc.DivisionId, tc.Division.Name }) // group by unique division
                .Select(g => new TeacherDivisionDTO
                {
                    DivisionId = g.Key.DivisionId,
                    DivisionName = g.Key.Name
                })
                .ToListAsync();
        }
        public async Task<List<TeacherSubjectDTO>> GetSubjectsByTeacherClassAndDivisionAsync(string teacherId, int classId, int divisionId)
        {
            return await _context.TeacherAllocations
                .Where(ta => ta.TeacherId == teacherId && ta.ClassId == classId && ta.DivisionId == divisionId)
                .Include(ta => ta.Subject)
                .Select(ta => new TeacherSubjectDTO
                {
                    SubjectId = ta.SubjectId,
                    SubjectName = ta.Subject.Name,
                    SubjectTypeName = ta.Subject.SubjectType.ToString()
                })
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<ClassResponseDto>> GetClassesByStageAsync(int academicsStageId)
        {
            var classes = await _context.Academicclasses
                .Where(ac => ac.levelId == academicsStageId)
                .Include(ac => ac.classes) // include the Class navigation
                .Select(ac => new ClassResponseDto
                {
                    ClassId = ac.classes.ClassId,
                    ClassName = ac.classes.Name // adjust property name if different
                })
                .ToListAsync();

            return classes;
        }


        //   private void ValidateClassNameInSchoolRange(
        //string className,
        //lowestgradeoffered schoolLowest,
        //highestgradeoffered schoolHighest)
        //   {
        //       if (string.IsNullOrWhiteSpace(className))
        //           throw new ArgumentException("Class name cannot be empty.");

        //       var normalizedClassName = className.Replace(" ", "");

        //       // Make sure the input is NOT a raw number like "5"
        //       if (int.TryParse(normalizedClassName, out _))
        //           throw new InvalidOperationException("Numeric class names like '5' are not allowed. Use names like 'Grade1'.");

        //       // Try parsing class name to enum
        //       if (!Enum.TryParse<lowestgradeoffered>(normalizedClassName, true, out var requestedClass))
        //           throw new InvalidOperationException($"Invalid class name '{className}'. Please enter a valid grade like 'Grade1', 'UKG', etc.");

        //       // Validate range
        //       if (requestedClass < schoolLowest || requestedClass > (lowestgradeoffered)schoolHighest)
        //       {
        //           throw new InvalidOperationException(
        //               $"Class '{className}' is outside the allowed range ({schoolLowest} to {schoolHighest}).");
        //       }
        //   }

        public async Task<byte[]> GenerateClassDivisionExcelTemplateAsync(int schoolId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Class_Division_Template");

            // 🔹 Headers
            var headers = new[] { "ClassName", "DivisionName", "Capacity", "Location", "RoomNumber", "TeacherName" };

            // 🔹 Only ClassName and DivisionName are required
            var requiredFields = new HashSet<string>(new[] { "ClassName", "DivisionName" }, StringComparer.OrdinalIgnoreCase);

            // --- Write headers with red asterisk ---
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Style.Font.Bold = true;
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Add header text
                cell.Value = headers[i];

                // Add red asterisk for required fields
                if (requiredFields.Contains(headers[i]))
                {
                    var rt = cell.RichText.Add(" *");
                    rt.Bold = true;
                    rt.Color = Color.Red;
                }
            }

            // 🔹 Style header row
            using (var range = worksheet.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Font.Color.SetColor(Color.Black);
            }

            worksheet.Cells[1, 1, 1, headers.Length].AutoFitColumns();

            // --- Lookup sheet ---
            var lookupSheet = package.Workbook.Worksheets.Add("Lookups");
            lookupSheet.Hidden = eWorkSheetHidden.VeryHidden;

            // 🔹 Fetch Teacher Full Names
            var teachers = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                join user in _context.Users on userRole.UserId equals user.Id
                where role.NormalizedName == "TEACHER_ACADEMIC_ADMIN"
                      && user.SchoolId == schoolId
                      && !user.IsDeleted
                      && user.Status == UserStatus.Active
                select new
                {
                    user.FirstName,
                    user.MiddleName,
                    user.LastName
                }
            ).AsNoTracking().ToListAsync();

            var teacherNames = teachers
                .Select(t => string.Join(" ", new[] { t.FirstName, t.MiddleName, t.LastName }
                .Where(name => !string.IsNullOrWhiteSpace(name)))).ToList();


            int rowCount = Math.Max(teacherNames.Count, 1);
            // 🔹 Fill lookup sheet
            for (int i = 0; i < teacherNames.Count; i++)
                lookupSheet.Cells[i + 1, 1].Value = teacherNames[i];

            package.Workbook.Names.Add("TeacherList", lookupSheet.Cells[1, 1, rowCount, 1]);

            // 🔹 Dropdown for TeacherName (Column F)
            var validation = worksheet.DataValidations.AddListValidation("F2:F1000");
            validation.Formula.ExcelFormula = "TeacherList";
            validation.ShowErrorMessage = true;
            validation.ErrorStyle = ExcelDataValidationWarningStyle.stop;
            validation.ErrorTitle = "Invalid Selection";
            validation.Error = "Please select a valid Teacher Name from the list.";
            validation.ShowInputMessage = true;
            validation.PromptTitle = "Select Teacher";
            validation.Prompt = "Choose a teacher from the dropdown list.";

            // --- Format columns ---
            worksheet.Cells.AutoFitColumns();
            worksheet.View.FreezePanes(2, 1);

            return package.GetAsByteArray();
        }

        public async Task<byte[]> DownloadClassDivisionReportV2Async(int schoolId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Class_Division_Report");

            // 🔹 Headers (with SL column)
            var headers = new[] { "SL", "ClassName", "DivisionName", "Capacity", "Location", "RoomNumber", "TeacherName" };

            // --- Write headers ---
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Style.Font.Bold = true;
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Value = headers[i];
            }

            // Style header row
            using (var range = worksheet.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

            // 🔹 Fetch data from GetAllClassVersionTwoAsync
            var classDivisions = await GetAllClassVersionTwoAsync(schoolId);
            if (classDivisions == null || !classDivisions.Any())
                return package.GetAsByteArray(); // Return empty sheet if no data

            // 🔹 Fill data
            int rowNumber = 2;
            int sl = 1;
            foreach (var c in classDivisions)
            {
                if (c.Divisions == null || !c.Divisions.Any())
                    continue;

                foreach (var div in c.Divisions)
                {
                    worksheet.Cells[rowNumber, 1].Value = sl++; // SL
                    worksheet.Cells[rowNumber, 2].Value = c.Name; // ClassName
                    worksheet.Cells[rowNumber, 3].Value = div.DivisionName; // DivisionName
                    worksheet.Cells[rowNumber, 4].Value = div.Capacity; // Capacity
                    worksheet.Cells[rowNumber, 5].Value = div.Locaion; // Location (note your model spelling)
                    worksheet.Cells[rowNumber, 6].Value = div.RoomNumber; // RoomNumber

                    // 🔹 Combine teacher names from ClassTeacher list
                    var teacherNames = div.ClassTeacher != null
                        ? string.Join(", ", div.ClassTeacher
                            .Where(t => !string.IsNullOrWhiteSpace(t.Name))
                            .Select(t => t.Name))
                        : string.Empty;

                    worksheet.Cells[rowNumber, 7].Value = teacherNames;       // TeacherName(s)

                    rowNumber++;
                }
            }
            worksheet.Cells.AutoFitColumns();
            worksheet.View.FreezePanes(2, 1);

            return package.GetAsByteArray();
        }

        public async Task<ExcelImportResultDto> UploadClassDivisionTemplateAsync(IFormFile file, int schoolId)
        {
            var result = new ExcelImportResultDto();

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets["Class_Division_Template"];
            if (worksheet == null)
                throw new InvalidOperationException("Template sheet 'Class_Division_Template' not found in uploaded file.");

            // --- Prefetch all active teachers for the school (once only)
            var teachers = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                join user in _context.Users on userRole.UserId equals user.Id
                where user.SchoolId == schoolId &&
                      role.NormalizedName == "TEACHER_ACADEMIC_ADMIN" &&
                      !user.IsDeleted &&
                      user.Status == UserStatus.Active
                select new
                {
                    user.Id,
                    user.FirstName,
                    user.MiddleName,
                    user.LastName
                }
            ).AsNoTracking().ToListAsync();

            // --- Normalize teacher names in memory for comparison
            string Normalize(string input) =>
                string.Join(" ", input.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries));

            var normalizedTeachers = teachers
                .Select(t => new
                {
                    t.Id,
                    FullName = Normalize($"{t.FirstName} {t.MiddleName} {t.LastName}")
                })
                .ToList();

            int row = 2; // Start after header
            while (worksheet.Cells[row, 1].Value != null)
            {
                try
                {
                    var rowDto = new ExcelClassDivisionRowDto
                    {
                        ClassName = worksheet.Cells[row, 1].GetValue<string>()?.Trim(),
                        DivisionName = worksheet.Cells[row, 2].GetValue<string>()?.Trim(),
                        Capacity = worksheet.Cells[row, 3].GetValue<int>(),
                        Location = worksheet.Cells[row, 4].GetValue<string>()?.Trim(),
                        RoomNumber = worksheet.Cells[row, 5].GetValue<string>()?.Trim(),
                        TeacherName = worksheet.Cells[row, 6].GetValue<string>()?.Trim(),
                    };

                    // --- Validate minimal required fields
                    if (string.IsNullOrEmpty(rowDto.ClassName) || string.IsNullOrEmpty(rowDto.DivisionName))
                        throw new Exception($"Missing Class or Division name at row {row}.");

                    // --- Resolve teacher by normalized full name
                    string? teacherId = null;
                    if (!string.IsNullOrWhiteSpace(rowDto.TeacherName))
                    {
                        var normalizedInput = Normalize(rowDto.TeacherName);
                        var teacher = normalizedTeachers.FirstOrDefault(x => x.FullName == normalizedInput);

                        if (teacher != null)
                            teacherId = teacher.Id;
                        else
                            throw new Exception($"Teacher '{rowDto.TeacherName}' not found (row {row}).");
                    }

                    // --- Map to DTO used in your existing AddClassVersionTwoAsync
                    var addDto = new AddClassWithDivisionsDto
                    {
                        ClassName = rowDto.ClassName,
                        DivisionName = rowDto.DivisionName,
                        Capacity = rowDto.Capacity,
                        Location = rowDto.Location,
                        RoomNumber = rowDto.RoomNumber,
                        TeacherId = teacherId ?? string.Empty,
                        Stream = "",
                        SchoolId = schoolId
                    };

                    await AddClassVersionTwoAsync(addDto); // Use your existing logic
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Row {row}: {ex.Message}");
                    result.FailedCount++;
                }

                row++;
            }

            return result;
        }

    }
}

