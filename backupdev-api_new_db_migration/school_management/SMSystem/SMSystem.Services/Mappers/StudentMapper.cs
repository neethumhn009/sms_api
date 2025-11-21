using DocumentFormat.OpenXml.Office2010.Excel;
using Humanizer;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Mappers;

namespace SMSystem.Services.Mappers
{
    public static class StudentMapper
    {
        // Converting the Student Object into GetStudentDTO for control overposting or restricting access of the student data
        public static GetStudentDTO ToGetStudent(this Student student)
        {
            // Handle "N/A" logic
            int? GetIdOrNull(string? value, int? id) =>
                string.Equals(value, "N/A", StringComparison.OrdinalIgnoreCase) ? null : id;

            string GetNameOrEmpty(string? value) =>
                string.Equals(value, "N/A", StringComparison.OrdinalIgnoreCase) ? "" : value ?? "";

            // Class data handling
            var classInfo = student.Class != null ? new Class
            {
                ClassId = student.Class.ClassId,
                Name = student.Class.Name
            } : new Class { ClassId = 0, Name = "No Class Assigned" };

            // Division data handling
            var divisionInfo = student.Division != null ? new Division
            {
                DivisionId = student.Division.DivisionId,
                Name = student.Division.Name
            } : new Division { DivisionId = 0, Name = "No Division Assigned" };

            var medicalStatus = (student.medications != null && student.medications.Any())
        ? " Medication"
        : "Healthy";
            var parents = student.ParentStudents?.Select(p => new GetStudentParentDto
            {
                Id = p.ParentId,
                FirstName = p.Parent.FirstName,
                LastName = p.Parent.LastName,
                Email = p.Parent.Email,
                PhoneNumber = p.Parent.PhoneNumber,
                Qualification = p.Parent.Qualification,
                Profession = p.Parent.Profession,
                RelationShip = p.Parent.Relationship,
                isParentLoginRequired = p.Parent.isParentLoginRequired,
              
                
            }).ToList() ?? new List<GetStudentParentDto>();

            return new GetStudentDTO
            {
                StudentId = student.StudentId,
                StudentCodePrefix = student.StudentCodePrefix,
                StudentCodeNumber = student.StudentCodeNumber,
                AdmissionPrefix = student.AdmissionPrefix,
                AdmissionNumber = student.AdmissionNumber,
                academicyearId = student.AcademicYearId,
                AcademicYear = student.AcademicYear != null
                                        ? $"{student.AcademicYear.StartDate:MM/dd/yyyy} - {student.AcademicYear.EndDate:MM/dd/yyyy}"
                                        : null,
                RollNo = (student.RollNo == 0 ? null : student.RollNo),
                FirstName = student.FirstName,
                MiddleName = student.MiddelName ?? "",
                LastName = student.LastName,
                Email = student.Email,
                dob = student.dob,
                Gender = student.Gender,
                AdmissionDate = student.AdmissionDate,
                AadhaarCardNumber = student.AadhaarCardNumber ,
                Address = student.Address ?? "",
                //City = student.City,
                //State = student.State,
                Landmark = student.Landmark ?? "",
                PinCode = student.PinCode == 0 ? null : student.PinCode,

                Mobile = student.Mobile,
                IsBusFacilityEnabled = student.IsBusFacilityEnabled,
                RequestedPickupPoint = CleanString(student.RequestedPickupPoint),
                AlternativeMobile = student.AlternateMobile,
                BloodType = CleanString(student.BloodType),
                City=CleanString(student.City),
                ProfileImageName = CleanString(student.ProfileImageName),
                TransferCertificate = CleanString(student.TransferCerificate),
                TransferCertificateno=CleanString(student.transfercertificateno),
                OCICard = CleanString(student.Ocicard),
                passportcopy = CleanString(student.passportcopy),
                MarkList = student.Marklist,
                PreviousSchoolName = CleanString(student.PreviousSchoolName),
                BoardPreviousSchool = student.BoardPreviousSchool,
                PreviousSchoolAddress = student.PreviousSchoolAddress,
                BirthCertificate = CleanString(student.BirthCertificate),
                State = GetIdOrNull(student.nameofstates?.Name, student.mystateId),
                statename = student.nameofstates?.Name ?? "null",
                category=student.category ?? "",
                district = GetIdOrNull(student.District?.Name, student.mydistrictId),
                districtname = student.District?.Name ?? "null",
                nationalityId = student.nationalityId,
                nationalityname = student.Nationality?.Name ?? "null",
                residentstatusId = GetIdOrNull(student.ResidentStatuses?.Name, student.residentstatus),
                residentstatusname = student.ResidentStatuses?.Name ?? "null",
                reasonforleaving = CleanString(student.transportmode),
                religionId = GetIdOrNull(student.Religion?.Name, student.ReligionId),
                religionname = student.Religion?.Name ?? "null",


                casteId = GetIdOrNull(student.Caste?.Name, student.casteId),
                castename = student.Caste?.Name ?? "null",
                mothertongueId = GetIdOrNull(student.MotherTongue?.Name, student.mothertongueId),
                mothertonguename = student.MotherTongue?.Name ?? "null",

                lastclassattende = CleanString(student.lastclassattende),
                classto = CleanString(student.classto),
                yearfrom = CleanString(student.yearfrom),
                yearto = CleanString(student.yearto),
                specificsyllabus = CleanString(student.specificsyllabus),
                
                issibiling = student.issibiling,
                firstlanguage = (student.language == null || student.language == firstlanguage.NA)
                ? null
                : student.language,

                curriculum = (student.curriculums == null || student.curriculums == curriculum.NA)
                ? null
                : student.curriculums,

                transportmode = CleanString(student.transportmode),
                sendlogincredentials = student.StudentParentLoginSettings
    .FirstOrDefault()?.SendLoginCredentials,
                logincredentialsnotifyby = student.StudentParentLoginSettings
    .FirstOrDefault()?.NotifyBy,
                isparentemployed=student.isparentstaff,

                //Religion = student.Religion,
                Class = classInfo.ToGetClassesDTO(),
                Division = divisionInfo.ToGetDivision(),
                Parents = parents,
                cocurriculumactivities = student.AreaOfInteresets
                                        .Select(s => new AreaOfIntereset { Id = s.Id, Areaofinterest = s.Areaofinterest })
                                        .ToList(),
                studentsibilings = student.Studentsibilings?
  .Select(s => new StudentsibilingDTO
  {
      Id = s.Id,
      sibilingname = s.sibilingname,
      ClassId = s.ClassId ?? 0,
      ClassName = s.Class?.Name,
      DivisionId = s.divisionId ?? 0,
      DivisionName = s.Division?.Name
  })

    .ToList() ?? new List<StudentsibilingDTO>(),

                languagesknown = student.studentlanguages.Select(s => new studentlanguage { Id = s.Id, languages = s.languages }).ToList(),
                MedicalStatus = medicalStatus
            };
        }

        // Conveting the CreateStudentDTO data into Student to insert into database 
        // DTO came from the request body
        // controling Client to overposting the student data, like Student Id , adminssionNumber is autogentrating so there is no need to create by the client
        public static Student ToCreateStudent(this CreateStudentDTO studentDto, int? casteId)
        {
            return new Student
            {
                FirstName = studentDto.FirstName,
                MiddelName = studentDto.MiddleName,
                LastName = studentDto.LastName,
                //Email = studentDto.Email,
                dob = studentDto.dob,
                Gender = studentDto.Gender,
                //RollNo = studentDto.RollNo,
                AdmissionDate = studentDto.AdmissionDate,
                AadhaarCardNumber = studentDto.AadhaarCardNumber,
            


                ProfileImageFile = studentDto.ProfileImageFile,
                //nationalityId = studentDto.NationalityId,
                //mothertongueId = studentDto.MothertongueId,

                //residentstatus = studentDto.residentstatusId,
                category = string.IsNullOrWhiteSpace(studentDto.category) ? "N/A" : studentDto.category,
                SchoolId = studentDto.SchoolId,
                ////Mobile = studentDto.Mobile,
                BloodType = string.IsNullOrWhiteSpace(studentDto.BloodType) ? "N/A" : studentDto.BloodType,
                //ReligionId = studentDto.ReligionId,
                //casteId = studentDto.casteId,
                //IsBusFacilityEnabled = studentDto.IsBusFacilityEnabled,
                //RequestedPickupPoint = studentDto.RequestedPickupPoint,
                //AcademicYearId = studentDto.AcademicYearId
                //mystateId = studentDto.stateId,
                //mycityId = studentDto.districtId,
                Address = string.IsNullOrWhiteSpace(studentDto.Address) ? "N/A" : studentDto.Address,
                Landmark = string.IsNullOrWhiteSpace(studentDto.landmark) ? "N/A" : studentDto.landmark,
                City = string.IsNullOrWhiteSpace(studentDto.city) ? "N/A" : studentDto.city,
                PinCode = studentDto.pincode ?? 0,
                nationalityId = NormalizeForeignKey(studentDto.NationalityId),
                mystateId = NormalizeForeignKey(studentDto.stateId),
                mydistrictId = NormalizeForeignKey(studentDto.districtId),
                mothertongueId = NormalizeForeignKey(studentDto.MothertongueId),
                residentstatus = NormalizeForeignKey(studentDto.residentstatusId),
                ReligionId = NormalizeForeignKey(studentDto.ReligionId),
                casteId = NormalizeForeignKey(casteId),



            };

        }
        public static Student ToCreateContactDetails(this CreateConteactDetailsDTO studentModel)
        {
            return new Student
            {
                Address = studentModel.Address,
                //City = studentModel.City,
                //State = studentModel.State,
                //Mobile = studentModel.Mobile,
                PinCode = studentModel.PinCode,
                Landmark = studentModel.Landmark,
                AlternateMobile = studentModel.AlternativeMobile
            };
        }

        public static GetStudentParentDto ToGetStundetParentDto(this Parent parentModel)
        {
            return new GetStudentParentDto
            {
                Id = parentModel.Id,
                FirstName = parentModel.FirstName,
                LastName = parentModel.LastName,
                PhoneNumber = parentModel.PhoneNumber,
                Email = parentModel.Email,
                RelationShip = parentModel.Relationship,
                //ProfilePicture = parentModel.ProfileImageName
            };
        }

        public static Student ToUpdateStudent(this UpdateStudentDto studentDto, int? casteId)
        {
            return new Student
            {
                FirstName = studentDto.FirstName,
                MiddelName = studentDto.MiddleName,
                LastName = studentDto.LastName,
                //Email = studentDto.Email,
                dob = studentDto.dob,
                Gender = studentDto.Gender,
                //Mobile = studentDto.Mobile,
                AdmissionDate = studentDto.AdmissionDate,
                ProfileImageFile = studentDto.ProfileImageFile,
                ReligionId = studentDto.ReligionId,
                BloodType = studentDto.BloodType,
                casteId = casteId,
                nationalityId = studentDto.NationalityId,
                residentstatus = studentDto.residentstatusId,
                mothertongueId = studentDto.MothertongueId,
                category = studentDto.category,
                AadhaarCardNumber = studentDto.AadhaarCardNumber,
                mystateId = studentDto.stateId,
                mydistrictId = studentDto.districtId,
                Address = studentDto.address,
                Landmark = studentDto.landmark,
                PinCode = studentDto.pincode ?? 0,
                City=studentDto.city,

            };
        }

        public static GetStudentNameDTO ToGetStudentName(this Student studentname)
        {
            return new GetStudentNameDTO
            {
                StudentCodePrefix = studentname.StudentCodePrefix,
                StudentCodeNumber = studentname.StudentCodeNumber,
                FirstName = studentname.FirstName,
                MiddleName = studentname.MiddelName,
                LastName = studentname.LastName,

            };
        }

        public static GetStudentTeachersDto ToGetStundetTeacherDto(this TeacherClass parentModel)
        {
            return new GetStudentTeachersDto
            {
                TeacherId = parentModel.TeacherId,
                TeacherName = parentModel.Teacher.FirstName + " " + parentModel.Teacher.LastName,
                SubjectId = parentModel.Teacher.TeacherSubject.First().subjectId,
                SubjectName = parentModel.Teacher.TeacherSubject.First().Subject.Name,
            };
        }
        public static GetStudentDTO ToFilterStudent(this Student student)
        {

            if (student == null)
                return null;
            var ClassData = student.Class != null ? new Class
            {
                ClassId = student.Class.ClassId,
                Name = student.Class.Name
            } : new Class { ClassId = 0, Name = "no Class assigned" };

            var DivisionData = student.Division != null ? new Division
            {
                DivisionId = student.Division.DivisionId,
                Name = student.Division.Name
            } : new Division { DivisionId = 0, Name = "no Division assigned" };

            var fullName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim();

            return new GetStudentDTO
            {
                AdmissionNumber = student.AdmissionNumber,
                Name = fullName,
                RollNo = student.RollNo,
                AdmissionDate = student.AdmissionDate,
                Class = ClassData.ToGetClassesDTO(),
                Division = DivisionData.ToGetDivision(),
                Gender = student.Gender,
                Mobile = student.Mobile,
                Email = student.Email
            };
        }
        public static GetStudentDTO ToStudentDto(this Student student)
        {
            if (student == null)
                return null;
            var ClassData = student.Class != null ? new Class
            {
                ClassId = student.Class.ClassId,
                Name = student.Class.Name
            } : new Class { ClassId = 0, Name = "no Class assigned" };

            var DivisionData = student.Division != null ? new Division
            {
                DivisionId = student.Division.DivisionId,
                Name = student.Division.Name
            } : new Division { DivisionId = 0, Name = "no Division assigned" };

            var fullName = $"{student.FirstName} {(string.IsNullOrEmpty(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim();

            return new GetStudentDTO
            {
                AdmissionNumber = student.AdmissionNumber,
                Name = fullName,
                RollNo = student.RollNo,
                AdmissionDate = student.AdmissionDate,
                Class = ClassData.ToGetClassesDTO(),
                Division = DivisionData.ToGetDivision(),
                Gender = student.Gender,
                Mobile = student.Mobile,
                Email = student.Email
            };
        }

        public static Student ConvertAcademicDetailToStudent(this CreateAcademicDetailsDto academicDetailsDto)
        {

            return new Student
            {
                ClassId = academicDetailsDto.ClassId,
                //DivisionId = academicDetailsDto.DivisionId,
                DivisionId = NormalizeForeignKey(academicDetailsDto.DivisionId),
                PreviousSchoolName = academicDetailsDto.PreviousSchoolName,
                AcademicYearId = academicDetailsDto.Academicyear,
                previousadmissionnumber = academicDetailsDto.previousadmissionnumber,
                lastclassattende = academicDetailsDto.lastclassattende,
                classto = academicDetailsDto.classto,
                yearfrom = academicDetailsDto.yearfrom,
                yearto = academicDetailsDto.yearto,
                issibiling = academicDetailsDto.Hassibilings,
                reasonforleaving = academicDetailsDto.Reason,
                transportmode = academicDetailsDto.transport,
                IsBusFacilityEnabled = academicDetailsDto.IsBusFacilityEnabled,
                RequestedPickupPoint = academicDetailsDto.RequestedPickupPoint,
                curriculums = academicDetailsDto.syllabus,
                specificsyllabus = academicDetailsDto.specificsyllabus,
                language = academicDetailsDto.firstlanguage,
                transfercertificateno=academicDetailsDto.Transfercertificateno,
                SchoolStreamId = academicDetailsDto.SchoolStreamId,
                //BoardPreviousSchool = academicDetailsDto.BoardPreviousSchool,
                //PreviousSchoolAddress = academicDetailsDto.PreviousSchoolAddress,
                AreaOfInteresets = academicDetailsDto.Cocurricularactivities?.Select(interest => new AreaOfIntereset
                {
                    Areaofinterest = interest // Assuming `AreaOfIntereset` has a `Name` property
                }).ToList(),
                studentlanguages = academicDetailsDto.languagesknown?.Select(lan => new studentlanguage
                {
                    languages = lan
                }).ToList(),
                Studentsibilings = academicDetailsDto.Siblings?.Select(s => new Studentsibiling
                {
                    sibilingname = s.Name,
                    ClassId = s.ClassId,
                    divisionId = s.DivisionId
                }).ToList()


            };

        }
        public static medicalinformation addmedicaldto(this medicaldetailsdto dto)
        {
            return new medicalinformation
            {
                longtermmedicalcondition = dto.longtermmedicalcondition,
                Allergies = dto.Allergies,
                specialneeds = dto.specialneeds
            };
        }


        private static int? NormalizeForeignKey(int? id)
        {
            if (id == null || id == 0) return null;
            return id;
        }
        private static string CleanString(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Trim().ToUpper() == "N/A" ? "" : value;
        }
        // Helper for enum-to-string, hiding "0" = NA

        public static StudentListDto ToStudentListDto(this Student s)
        {
            return new StudentListDto
            {
                StudentId = s.StudentId,
                StudentName = $"{s.FirstName} {s.MiddelName} {s.LastName}".Trim(),
                AdmissionPrefix = $"{s.AdmissionPrefix }",
                AdmissionNumber = $"{s.AdmissionNumber}"
            };
        }

        public static IEnumerable<StudentListDto> ToStudentListDto(this IEnumerable<Student> list)
            => list.Select(s => s.ToStudentListDto());

    }
}
