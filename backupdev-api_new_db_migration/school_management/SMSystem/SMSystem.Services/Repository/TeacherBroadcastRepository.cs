using System;
using System.Globalization;
using System.IO;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BoradCastMessageDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Common.Exceptions;
using SMSystem.Services.Interfaces;
//using SMSystem.Services.Service.HubService;

namespace SMSystem.Services.Repository
{
    public class TeacherBroadcastRepository : ITeacherBroadcastRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TeacherBroadcastRepository> _logger;
        // private readonly IHubContext<BroadcastHub> _hubContext;
        public TeacherBroadcastRepository(ApplicationDbContext context, ILogger<TeacherBroadcastRepository> logger)
        {
            _context = context;
            _logger = logger;
            // _hubContext = hubContext;
        }

        public async Task<string> SendBroadcastMessageAsync(ClassBroadcastMessageRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting SendBroadcastMessageAsync for TeacherId: {TeacherId}, ClassId: {ClassId}, DivisionId: {DivisionId}", 
                request?.TeacherId, request?.ClassId, request?.DivisionId);

            if (request == null)
            {
                _logger.LogWarning("SendBroadcastMessageAsync called with null request");
                throw new BadRequestException("Request cannot be null.");
            }

            var classExists = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == request.ClassId, cancellationToken);
            if (classExists == null)
            {
                _logger.LogWarning("Class not found. ClassId: {ClassId}", request.ClassId);
                throw new NoDataFoundException("Class details not found");
            }

            var divisionExists = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == request.DivisionId, cancellationToken);
            if (divisionExists == null)
            {
                _logger.LogWarning("Division not found. DivisionId: {DivisionId}", request.DivisionId);
                throw new NoDataFoundException("Division details not found");
            }

            var teacherExists = await _context.Users.FirstOrDefaultAsync(t => t.Id == request.TeacherId, cancellationToken);
            if (teacherExists == null)
            {
                _logger.LogWarning("Teacher not found or unauthorized. TeacherId: {TeacherId}", request.TeacherId);
                throw new UnauthorizedAccessException("Unauthorized to send message");
            }

            try
            {
                string? attachmentUrl = null;
                string? attachmentFileName = null;
                string? attachmentFileType = null;

                // Handle file attachment if provided
                if (request.Attachment != null && request.Attachment.Length > 0)
                {
                    _logger.LogInformation("Processing file attachment. FileName: {FileName}, Size: {Size} bytes", 
                        request.Attachment.FileName, request.Attachment.Length);

                    // Create folder name using ClassId and DivisionId
                    var folderName = $"Class{request.ClassId}_Div{request.DivisionId}";
                    
                    // Generate unique filename with timestamp
                    var fileExtension = Path.GetExtension(request.Attachment.FileName);
                    var fileName = $"{request.TeacherId}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
                    var uploadsPath = Path.Combine("Uploads", "BroadcastAttachments", folderName);

                    _logger.LogDebug("Creating upload directory: {UploadsPath}", uploadsPath);

                    // Ensure directory exists
                    if (!Directory.Exists(uploadsPath))
                    {
                        Directory.CreateDirectory(uploadsPath);
                        _logger.LogInformation("Created directory: {UploadsPath}", uploadsPath);
                    }

                    var filePath = Path.Combine(uploadsPath, fileName);

                    // Save the file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await request.Attachment.CopyToAsync(stream, cancellationToken);
                    }

                    _logger.LogInformation("File saved successfully. Path: {FilePath}", filePath);

                    // Store relative path for URL access
                    attachmentUrl = Path.Combine(folderName, fileName).Replace("\\", "/");
                    attachmentFileName = request.Attachment.FileName;
                    attachmentFileType = request.Attachment.ContentType;
                }

                _logger.LogDebug("Creating BroadcastMessage entity");

                BroadcastMessage message = new BroadcastMessage
                {
                    Message = !string.IsNullOrEmpty(request.Message) ? request.Message.Trim() : request.Message,
                    TeacherId = request.TeacherId,
                    ClassId = request.ClassId,
                    DivisionId = request.DivisionId,
                    AttachmentUrl = attachmentUrl,
                    AttachmentFileName = attachmentFileName,
                    AttachmentFileType = attachmentFileType
                };

                await _context.BroadcastMessages.AddAsync(message, cancellationToken);
                
                _logger.LogDebug("Saving broadcast message to database");
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Broadcast message sent successfully. MessageId: {MessageId}, TeacherId: {TeacherId}, ClassId: {ClassId}, DivisionId: {DivisionId}", 
                    message.Id, request.TeacherId, request.ClassId, request.DivisionId);

                return "Messages sent successfully.";
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "Operation cancelled for broadcast message. TeacherId: {TeacherId}, ClassId: {ClassId}, DivisionId: {DivisionId}", 
                    request.TeacherId, request.ClassId, request.DivisionId);
                throw new BadRequestException("Operation was cancelled.");
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "File I/O error while saving attachment. TeacherId: {TeacherId}, FileName: {FileName}", 
                    request.TeacherId, request.Attachment?.FileName);
                throw new ApplicationException($"An error occurred while saving the attachment: {ex.Message}", ex);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while saving broadcast message. TeacherId: {TeacherId}, ClassId: {ClassId}, DivisionId: {DivisionId}", 
                    request.TeacherId, request.ClassId, request.DivisionId);
                throw new ApplicationException($"An error occurred while saving the message to database: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in SendBroadcastMessageAsync. TeacherId: {TeacherId}, ClassId: {ClassId}, DivisionId: {DivisionId}", 
                    request.TeacherId, request.ClassId, request.DivisionId);
                throw new ApplicationException($"An error occurred while sending messages: {ex.Message}", ex);
            }
        }


        public async Task<IEnumerable<ClassBroadcastMessageResponse>> ViewBroadcastMessageAsync(int classId, int divisionId, CancellationToken cancellationToken)
        {
            // Define India Standard Time zone (consistent with ViewBroadcastMessageByStudentAsync)
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var messages = await _context.BroadcastMessages
                .AsNoTracking()
                .Where(m => m.ClassId == classId &&
                m.DivisionId == divisionId)
                .OrderByDescending(m => m.SentAt)
                .Select(s => new
                {
                    s.Id,
                    s.TeacherId,
                    s.Message,
                    s.SentAt,
                    s.AttachmentUrl,
                    s.AttachmentFileName,
                    s.AttachmentFileType
                })
                .ToListAsync(cancellationToken);

            // Convert to IST and format consistently
            var response = messages.Select(s =>
            {
                // Handle unspecified DateTime kind by treating as UTC
                var timestamp = s.SentAt.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(s.SentAt, DateTimeKind.Utc)
                    : s.SentAt;

                // Convert to India Standard Time
                var istTime = TimeZoneInfo.ConvertTime(timestamp, indiaTimeZone);

                return new ClassBroadcastMessageResponse
                {
                    Id = s.Id,
                    TeacherId = s.TeacherId,
                    Message = s.Message,
                    Time = istTime.ToString("h:mm tt", CultureInfo.InvariantCulture),
                    Date = istTime.ToShortDateString(), // Add date for consistency
                    AttachmentUrl = !string.IsNullOrEmpty(s.AttachmentUrl) ? $"/Uploads/BroadcastAttachments/{s.AttachmentUrl}" : null,
                    AttachmentFileName = s.AttachmentFileName,
                    AttachmentFileType = s.AttachmentFileType
                };
            }).ToList();

            return response;
        }

        public async Task<IEnumerable<ClassBroadcastMessageResponse>> ViewBroadcastMessageByStudentAsync(int studentId, CancellationToken cancellationToken)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null)
            {
                throw new NoDataFoundException("Student not found");
            }

            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var messages = await _context.BroadcastMessages
                .Where(m => m.ClassId == student.ClassId &&
                m.DivisionId == student.DivisionId)
                .OrderByDescending(m => m.SentAt)
                .Select(s => new
                {
                    s.Id,
                    s.TeacherId,
                    s.Message,
                    s.SentAt,
                    s.AttachmentUrl,
                    s.AttachmentFileName,
                    s.AttachmentFileType
                })
                .ToListAsync();

            var response = messages.Select(s =>
            {
                var timestamp = s.SentAt.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(s.SentAt, DateTimeKind.Utc)
                    : s.SentAt;

                var formattedTime = TimeZoneInfo.ConvertTime(timestamp, indiaTimeZone);

                return new ClassBroadcastMessageResponse
                {
                    Id = s.Id,
                    TeacherId = s.TeacherId,
                    Message = s.Message,
                    Time = formattedTime.ToString("h:mm tt", CultureInfo.InvariantCulture),
                    Date = formattedTime.ToShortDateString(),
                    AttachmentUrl = !string.IsNullOrEmpty(s.AttachmentUrl) ? $"/Uploads/BroadcastAttachments/{s.AttachmentUrl}" : null,
                    AttachmentFileName = s.AttachmentFileName,
                    AttachmentFileType = s.AttachmentFileType
                };
            }).ToList();

            return response;
        }
    }
}