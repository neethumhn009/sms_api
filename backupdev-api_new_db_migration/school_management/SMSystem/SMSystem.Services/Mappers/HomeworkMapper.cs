using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace SMSystem.Services.Mappers
{
    public static class HomeworkMapper
    {
        public static GetHomeworkDTO ToGetHomework(this Homework homework)
        {
            return new GetHomeworkDTO
            {
                HomeworkId = homework.HomeworkId,
                schoolId=homework.schoolId,
                academicyearId=homework.academicyearId,
                ClassId = homework.classId,
                DivisionId = homework.DivisionId,
                SubjectId = homework.SubjectId,
                DescriptionText = homework.DescriptionText,
                DescriptionFileName = homework.DescriptionFileName,
                DueDate = homework.DueDate,
                AssignedDate = homework.CreatedDate,
                TeacherId = homework.TeacherId, // This will be null if not assigned
                TeacherName = homework.Teacher != null ?
                       $"{homework.Teacher.FirstName} {homework.Teacher.MiddleName} {homework.Teacher.LastName}".Trim() :
                       "Unknown",
                SubjectName = homework.Subject?.Name, // Default to "Unknown" if null
                ClassName = homework.Class?.Name ?? "Unknown", // Default to "Unknown" if null
                DivisionName = homework.Division?.Name ?? "Unknown",// Default to "Unknown" if null
                                                                    // RollNo=homework.Student.RollNo
            };

        }
        public static Homework ToCreateHomework(this CreateHomeworkDTO homeworkDTO)
        {
            return new Homework
            {   schoolId=homeworkDTO.schoolId,
                 academicyearId=homeworkDTO.academicyearId,
                classId = homeworkDTO.ClassId,
                DivisionId = homeworkDTO.DivisionId,
                SubjectId = homeworkDTO.SubjectId,
                DescriptionText = homeworkDTO.DescriptionText,
                DescriptionFileName = homeworkDTO.DescriptionFile != null ? homeworkDTO.DescriptionFile.FileName : null, // ✅ Check for null before accessing
                DueDate = homeworkDTO.DueDate,
                TeacherId = homeworkDTO.TeacherId,
                // assign_teacherId = homeworkDTO.assign_teacherId
            };
        }




        public static StudentHomeworkDTO ToGetStudentHomework(this Homework homework)
        {
            if (homework == null) throw new ArgumentNullException(nameof(homework));

            return new StudentHomeworkDTO
            {
                HomeworkId = homework.HomeworkId,
                StudentId = homework.StudentId,
                StudentName = homework.Student?.FirstName + (homework.Student?.LastName != null ? " " + homework.Student.LastName : string.Empty) ?? "Unknown",
                TeacherId = homework.TeacherId,
                TeacherName = homework.Teacher != null
                    ? $"{homework.Teacher.FirstName} {homework.Teacher.MiddleName} {homework.Teacher.LastName}".Trim()
                    : "Unknown",
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                classId = homework.classId,
                ClassName = homework.ClassName,
                DivisionId = homework.DivisionId,
                DivisionName = homework.DivisionName,
                RollNo = homework.Student?.RollNo ?? 0, // or another default value or exception
                DueDate = homework.DueDate,
                DescriptionText = homework.DescriptionText,
                DescriptionFileName = homework.DescriptionFileName,
            };
        }





        public static StudentHomeworkDTO ToGetAllStudentHomework(this Homework homework)
        {
            if (homework == null) throw new ArgumentNullException(nameof(homework));

            return new StudentHomeworkDTO
            {
                HomeworkId = homework.HomeworkId,
                StudentId = homework.StudentId,
                StudentName = homework.Student?.FirstName + (homework.Student?.LastName != null ? " " + homework.Student.LastName : string.Empty) ?? "Unknown",
                TeacherId = homework.TeacherId,
                TeacherName = homework.Teacher != null
                    ? $"{homework.Teacher.FirstName} {homework.Teacher.MiddleName} {homework.Teacher.LastName}".Trim()
                    : "Unknown",
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                classId = homework.classId,
                ClassName = homework.ClassName,
                DivisionId = homework.DivisionId,
                DivisionName = homework.DivisionName,
                RollNo = homework.Student?.RollNo ?? 0, // or another default value or exception
                DueDate = homework.DueDate,
                DescriptionText = homework.DescriptionText,
                DescriptionFileName = homework.DescriptionFileName,
            };
        }

        public static GetHomeworkCorrectionDTO ToGetHomeworkCorrection(this HomeworkCorrection homeworkCorrection)
        {
            var homework = homeworkCorrection.Homework; // Get the related Homework entity
            var teacher = homework?.Teacher;

            return new GetHomeworkCorrectionDTO
            {
                HWCorectionId = homeworkCorrection.HWCorectionId,
                StudentId = homeworkCorrection.StudentId ?? 0,
                RollNo = homeworkCorrection.Student?.RollNo ?? 0, // Safe navigation, fallback to 0 if null
                StudentName = homeworkCorrection.Student != null
                    ? $"{homeworkCorrection.Student.FirstName?.Trim()} {homeworkCorrection.Student.MiddelName?.Trim()} {homeworkCorrection.Student.LastName?.Trim()}".Trim()
                    : "Unknown", // Default value if Student is null
                SubmittedFileName = homeworkCorrection.SubmittedFileName,
                Status = homeworkCorrection.Status,
                Remarks = homeworkCorrection.Remarks,
                Reviewstatus=homeworkCorrection.Reviewstatus,
                HomeworkId = homeworkCorrection.HomeworkId,
                SubjectId = homework?.SubjectId ?? 0, // Fallback to 0 if homework is null
                SubjectName = homework?.Subject?.Name ?? "Unknown", // Assuming Homework has a Subject property

                // Ensure classId and className are obtained from the Homework.Class entity
                //classId = homework?.Class?.ClassId ?? 0, // Assuming that Class has an Id property
                //ClassName = homework?.Class?.Name ?? "Unknown", // Now properly referencing the Class entity

                //// Same for DivisionId and DivisionName
                //DivisionId = homework?.DivisionId ?? 0,
                //DivisionName = homework?.Division?.Name ?? "Unknown",

                SubmittedAt = homeworkCorrection.SubmittedAt,
                //Description = homeworkCorrection.Description,
                TeacherId = teacher?.Id, // Safely accessing TeacherId
                TeacherName = teacher != null
                    ? $"{teacher.FirstName?.Trim()} {teacher.MiddleName?.Trim()} {teacher.LastName?.Trim()}".Trim()
                    : "Unknown"
            };
        }




        public static HomeworkCorrection ToCreateHomeworkCorrection(this CreateHomeworkCorrectionDTO homeworkCorrectionDTO)
        {
            return new HomeworkCorrection
            {
               
                StudentId = homeworkCorrectionDTO.StudentId,
                SubmittedFile = homeworkCorrectionDTO.SubmittedFile,
                SubmittedAt = homeworkCorrectionDTO.SubmittedAt,
                HomeworkId = homeworkCorrectionDTO.HomeworkId,
                Description = homeworkCorrectionDTO.Description,
                submitmode=homeworkCorrectionDTO.submitmode

            };
        }

        public static HomeworkCorrection ToUpdateHomeworkCorrection(this CreateUpdateHomeworkcorrectionDTO homeworkCorrectionDTO)
        {
            return new HomeworkCorrection
            {
               //TeacherId = homeworkCorrectionDTO.TeacherId,
                HWCorectionId = homeworkCorrectionDTO.HWCorectionId,
                // HomeworkId = homeworkCorrectionDTO.HomeworkId,
                //StudentId = homeworkCorrectionDTO.studentId,

                Status = homeworkCorrectionDTO.Status,
                Reviewstatus=homeworkCorrectionDTO.Reviewstatus,
                Remarks = homeworkCorrectionDTO.Remarks,
                
            };
        }

        public static GetUpdateHomeworkCorrectionDTO ToGetHomeworkCorrectionUpdate(this HomeworkCorrection homeworkCorrection)
        {
            var homework = homeworkCorrection.Homework;
            var teacher = homework?.Teacher;

            return new GetUpdateHomeworkCorrectionDTO
            {
                HWCorectionId = homeworkCorrection.HWCorectionId,
                TeacherId = teacher?.Id,
                TeacherName = teacher != null
                    ? $"{teacher.FirstName?.Trim()} {teacher.MiddleName?.Trim()} {teacher.LastName?.Trim()}".Trim()
                    : "Unknown",
                StudentId = homeworkCorrection.StudentId ?? 0,
                StudentName = homeworkCorrection.Student != null
                    ? $"{homeworkCorrection.Student.FirstName} {homeworkCorrection.Student.MiddelName} {homeworkCorrection.Student.LastName}".Trim()
                    : string.Empty,
                RollNo = homeworkCorrection.Student.RollNo,
                SubjectId = homework?.SubjectId??0,
                SubjectName = homework?.Subject?.Name ?? "Unknown",
                classId = homework?.classId ?? 0,
                ClassName = homework?.Class?.Name?? "Unknown", // Assuming Class has a ClassName property
                DivisionId = homework?.DivisionId ?? 0,
                DivisionName = homework?.Division?.Name?? "Unknown", // Assuming Division has a DivisionName property
                SubmittedFileName = homeworkCorrection.SubmittedFileName,
                Remarks = homeworkCorrection.Remarks,
                Status = homeworkCorrection.Status,
                Reviewstatus=homeworkCorrection.Reviewstatus,
                
                HomeworkId = homeworkCorrection.HomeworkId,
            };
        }



        public static StudentStausDTO ToGetHomeworkCorrectionStatus(this HomeworkCorrection homeworkCorrection)
        {
            var homework = homeworkCorrection.Homework;
            var teacher = homework?.Teacher;

            return new StudentStausDTO
            {
                HWCorectionId = homeworkCorrection.HWCorectionId,
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",

                TeacherId = homework.TeacherId,
                TeacherName = teacher != null
                    ? $"{teacher.FirstName} {teacher.MiddleName} {teacher.LastName}".Trim() : "Unknown",
                SubmittedFileName = homeworkCorrection.SubmittedFileName,
                Status = homeworkCorrection.Status,
                Remarks = homeworkCorrection.Remarks,

                StudentId = homeworkCorrection.StudentId ?? 0,
                StudentName = homeworkCorrection.Student != null
                    ? $"{homeworkCorrection.Student.FirstName} {homeworkCorrection.Student.MiddelName} {homeworkCorrection.Student.LastName}".Trim()
                    : string.Empty,
                RollNo = homeworkCorrection.Student.RollNo,
                classId = homework?.classId ?? 0,
                ClassName = homework?.Class?.Name ?? "Unknown", // Ensure Class.Name is accessed correctly
                DivisionId = homework?.DivisionId ?? 0,
                DivisionName = homework?.Division?.Name ?? "Unknown", // Ensure Division.Name is accessed correctly
            };
        }

        public static NotSubmittedStudnetsDTO ToGetNotSubmittingStudentStatus(this HomeworkCorrection homeworkCorrection)
        {
            var homework = homeworkCorrection.Homework;
            var teacher = homework?.Teacher;

            return new NotSubmittedStudnetsDTO
            {
                HomeworkId = homeworkCorrection.HomeworkId,
                StudentId = homework.StudentId ?? 0,
                StudentName = homeworkCorrection.Student != null
                    ? $"{homeworkCorrection.Student.FirstName} {homeworkCorrection.Student.MiddelName} {homeworkCorrection.Student.LastName}".Trim()
                    : string.Empty,
                RollNo = homeworkCorrection.Student.RollNo,
                ClassId = homework.classId,
                DivisionId=homework.DivisionId,
                SubjectId = homework.SubjectId,
                SubjectName = homework.Subject?.Name ?? "Unknown",
                DueDate= homework.DueDate,         
                Status = homeworkCorrection.Status,
                Remarks = homeworkCorrection.Remarks,
              
            };

        }

    }
}

