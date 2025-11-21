using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Services.Repository
{
    public class TeacherHomeWorkRepository : ITeacherHomeWorkInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        public TeacherHomeWorkRepository(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }
        public async Task<string?> ValidateHomeworkAsync(int classId, int divisionId)
        {
            var classExists = await _context.Classes.FindAsync(classId);
            if (classExists == null)
            {
                return $"Class with ID '{classId}' does not exist.";
            }

            var divisionExists = await _context.Divisions.FindAsync(divisionId);
            if (divisionExists == null)
            {
                return $"Division with ID '{divisionId}' does not exist.";
            }

            return null;
        }
        public async Task<TeacherHomeWork> AddHomeworkAsync(TeacherHomeWork teacherhomework)
        {
            _context.TeacherHomeWork.Add(teacherhomework);
            await _context.SaveChangesAsync();
            return teacherhomework;
        }
        public async Task<List<GetTeacherHomeWorkDTO>> GetAllHomeworksAsync()
        {
            return await _context.TeacherHomeWork
                .Include(h => h.Class)  // Include Class navigation property
                .Include(h => h.Division)  // Include Division navigation property
                .Select(h => new GetTeacherHomeWorkDTO
                {
                    Id = h.Id,
                    TeacherId = h.TeacherId,
                    ClassId = h.ClassId,  // Storing ClassId
                    ClassName = h.Class.Name,  // Fetch Class Name
                    DivisionId = h.DivisionId,  // Storing DivisionId
                    DivisionName = h.Division.Name,  // Fetch Division Name
                    Subject = h.Subject,
                    Description = h.Description,
                    AttachFile = h.AttachFile,
                    DueDate = h.DueDate
                })
                .ToListAsync();
        }
        public async Task<List<TeacherHomeWork>> GetHomeworkByTeacherAsync(string teacherId)
        {
            return await _context.TeacherHomeWork
                                 .Where(h => h.TeacherId == teacherId)
                                 .ToListAsync();
        }
        public async Task<HomeworkWithStudentStatusDTO> GetHomeworkWithStudentStatus(int homeworkId)
        {
            var homework = await _context.TeacherHomeWork
                .Where(h => h.Id == homeworkId)
                .Select(h => new HomeworkWithStudentStatusDTO
                {
                    HomeworkId = h.Id,
                    Students = _context.Students
                        .Where(s => s.ClassId == h.ClassId && s.DivisionId == h.DivisionId)
                        .Select(s => new StudentHomeworkDTO
                        {
                            StudentId=s.StudentId,
                            StudentName = s.FirstName + " " + s.LastName,
                            Status = _context.StudentHomeworkSubmissions
                                .Where(sh => sh.StudentId == s.StudentId && sh.HomeworkId == homeworkId)
                                .Select(sh => (TeacherHomeworkStatus?)sh.Status)
                                .FirstOrDefault() ?? TeacherHomeworkStatus.Pending, // Default value
                            ReviewStatus = _context.StudentHomeworkSubmissions
                                .Where(sh => sh.StudentId == s.StudentId && sh.HomeworkId == homeworkId)
                                .Select(sh => (TeacherHomeWorkReviewStatus?)sh.ReviewStatus)
                                .FirstOrDefault() ?? TeacherHomeWorkReviewStatus.NotReviewed, // Default value
                            TeacherRemark = _context.StudentHomeworkSubmissions
                                .Where(sh => sh.StudentId == s.StudentId && sh.HomeworkId == homeworkId)
                                .Select(sh => sh.TeacherRemark)
                                .FirstOrDefault()
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            return homework ?? new HomeworkWithStudentStatusDTO { HomeworkId = homeworkId };
        }
        public async Task<bool> UpdateOrInsertReviewStatusAsync(int homeworkId, int studentId, string teacherId, TeacherHomeWorkReviewStatus reviewStatus, string remark)
        {
            var existingRecord = await _context.StudentHomeworkSubmissions
                .FirstOrDefaultAsync(hc => hc.HomeworkId == homeworkId && hc.StudentId == studentId && hc.TeacherId == teacherId);

            if (existingRecord != null)
            {
                // Update existing record
                existingRecord.ReviewStatus = reviewStatus;
                existingRecord.TeacherRemark = remark;
                _context.StudentHomeworkSubmissions.Update(existingRecord);
            }
            else
            {
                // Insert new record
                var newRecord = new StudentHomeworkSubmission
                {
                    HomeworkId = homeworkId,
                    StudentId = studentId,
                    TeacherId = teacherId,
                    ReviewStatus = reviewStatus,
                    TeacherRemark = remark
                };
                await _context.StudentHomeworkSubmissions.AddAsync(newRecord);
            }

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> SendNotificationAsync(SendNotificationDTO dto)
        {
            // Check if the HomeworkId exists
            var homeworkExists = await _context.TeacherHomeWork
                .AnyAsync(h => h.Id == dto.HomeworkId);

            if (!homeworkExists)
            {
                return false; // Return false if the homework doesn't exist
            }

            var existingNotification = await _context.TeacherHomeworkNotification
                .FirstOrDefaultAsync(n => n.HomeworkId == dto.HomeworkId
                                       && n.TeacherId == dto.TeacherId
                                       && n.ParentId == dto.ParentId);

            if (existingNotification != null)
            {
                existingNotification.NotificationContent = dto.NotificationContent;
                existingNotification.SentAt = DateTime.UtcNow;
            }
            else
            {
                var newNotification = new TeacherHomeworkNotification
                {
                    NotificationContent = dto.NotificationContent,
                    HomeworkId = dto.HomeworkId,
                    TeacherId = dto.TeacherId,
                    ParentId = dto.ParentId,
                    SentAt = DateTime.UtcNow
                };

                _context.TeacherHomeworkNotification.Add(newNotification);
            }

            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteHomeworkAsync(int homeworkId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Delete from StudentHomeworkSubmissions
                var studentSubmissions = _context.StudentHomeworkSubmissions
                    .Where(s => s.HomeworkId == homeworkId);
                _context.StudentHomeworkSubmissions.RemoveRange(studentSubmissions);

                // Delete from TeacherHomeworkNotification
                var notifications = _context.TeacherHomeworkNotification
                    .Where(n => n.HomeworkId == homeworkId);
                _context.TeacherHomeworkNotification.RemoveRange(notifications);

                // Delete from TeacherHomeWork
                var homework = await _context.TeacherHomeWork
                    .FirstOrDefaultAsync(h => h.Id == homeworkId);
                if (homework == null)
                {
                    return false; // Homework not found
                }
                _context.TeacherHomeWork.Remove(homework);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<List<GetTeacherHomeWorkDTO>> GetFilteredHomeworksAsync(int? classId, int? divisionId, string? subject, string? description, DateTime? dueDate)
        {
            var query = _context.TeacherHomeWork.AsQueryable();

            if (classId.HasValue)
                query = query.Where(h => h.ClassId == classId.Value);

            if (divisionId.HasValue)
                query = query.Where(h => h.DivisionId == divisionId.Value);

            if (!string.IsNullOrEmpty(subject))
                query = query.Where(h => h.Subject.Contains(subject));

            if (!string.IsNullOrEmpty(description))
                query = query.Where(h => h.Description.Contains(description));

            if (dueDate.HasValue)
                query = query.Where(h => h.DueDate.Date == dueDate.Value.Date);

            return await query.Select(h => new GetTeacherHomeWorkDTO
            {
                Id = h.Id,
                TeacherId = h.TeacherId,
                ClassId = h.ClassId,
                ClassName = h.Class.Name,
                DivisionId = h.DivisionId,
                DivisionName = h.Division.Name,
                Subject = h.Subject,
                Description = h.Description,
                AttachFile = h.AttachFile,
                DueDate = h.DueDate
            }).ToListAsync();
        }
        public async Task<bool> UpdateHomeworkAsync(UpdateTeacherHomeworkDTO dto)
        {
            var homework = await _context.TeacherHomeWork.FindAsync(dto.Id);
            if (homework == null) return false;

            string? fileName = homework.AttachFile;
            string[] allowedExtensions = { ".jpg", ".png", ".pdf", ".docx" };

            // Save new file if provided
            if (dto.AttachFile != null)
            {
                fileName = await _fileService.SaveFileAsync(dto.AttachFile, allowedExtensions, "TeacherHomeWork");
                if (fileName == null) return false;
            }

            // Update values
            homework.ClassId = dto.ClassId;
            homework.DivisionId = dto.DivisionId;
            homework.Subject = dto.Subject;
            homework.Description = dto.Description;
            homework.AttachFile = fileName;
            homework.DueDate = dto.DueDate;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<StudentHomeworkSubmissionsDTO>> SearchStudentHomeworkAsync(
    string? studentName,
    TeacherHomeworkStatus? status,
    TeacherHomeWorkReviewStatus? reviewStatus)
        {
            var query = _context.StudentHomeworkSubmissions
                .Include(s => s.Student) // Join with Student table
                .Select(s => new StudentHomeworkSubmissionsDTO
                {
                    Id = s.Id,
                    HomeworkId = s.HomeworkId,
                    StudentId = s.StudentId,
                    StudentName = s.Student.FirstName + " " + s.Student.LastName,
                    Status = s.Status,
                    ReviewStatus = s.ReviewStatus,
                    TeacherRemark = s.TeacherRemark
                }).AsQueryable();

            if (!string.IsNullOrEmpty(studentName))
            {
                query = query.Where(s => s.StudentName.Contains(studentName));
            }

            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }

            if (reviewStatus.HasValue)
            {
                query = query.Where(s => s.ReviewStatus == reviewStatus.Value);
            }

            return await query.ToListAsync();
        }
        public async Task<GetStudentHomeworkDetails?> GetStudentHomeworkDetailsAsync(int homeworkId, int studentId)
        {
            var result = await _context.StudentHomeworkSubmissions
                .Include(s => s.Student)
                .Include(h => h.Homework)
                .Where(s => s.HomeworkId == homeworkId && s.StudentId == studentId)
                .Select(s => new GetStudentHomeworkDetails
                {
                    StudentId = s.StudentId,
                    StudentName = s.Student.FirstName + " " + s.Student.LastName,
                    ClassId = s.Student.ClassId,
                    DivisionId = s.Student.DivisionId,
                    RollNo=s.Student.RollNo,
                    DOB=s.Student.dob,
                    Address=s.Student.Address,
                    Mobile=s.Student.Mobile,
                    Email=s.Student.Email,
                    HomeworkId = s.HomeworkId,
                    Subject = s.Homework.Subject,
                    Description = s.Homework.Description,
                    DueDate = s.Homework.DueDate,
                    Status = s.Status,
                    ReviewStatus = s.ReviewStatus,
                    TeacherRemark = s.TeacherRemark
                })
                .FirstOrDefaultAsync();

            return result;
        }


    }
}
