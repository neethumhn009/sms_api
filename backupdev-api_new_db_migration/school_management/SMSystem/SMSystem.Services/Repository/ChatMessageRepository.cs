using Azure.Core;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;

using SMSystem.Entity.ModelDTO.ChatMessageDto;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Service.pushnotificationservices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class ChatMessageRepository : IChatMessage
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IFileService _fileService;
        private readonly PushNotificationService _pushService;
        private readonly NotificationService _notificationService;

        // Constructor
        public ChatMessageRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager, IFileService fileService, PushNotificationService pushService, NotificationService notificationService)
        {

            _context = context;
            _userManager = userManager;
            _fileService = fileService;
            _pushService = pushService;
            _notificationService = notificationService;

        }
        public async Task<List<GroupedChatThreadDto>> GetChatMessageThreadsAsync(string userId, string requestScheme, string requestHost)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            // 1. Fetch raw data without calling .ToLocalTime in LINQ-to-Entities
            var rawThreads = await _context.ChatMessages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => new
                {
                    ConversationPartnerId = g.Key,
                    LastMessage = g.OrderByDescending(m => m.Timestamp).FirstOrDefault().Message,
                    LastAttachmentUrl = g.OrderByDescending(m => m.Timestamp).FirstOrDefault().Attachments,
                    CreatedDate = g.Max(m => m.Timestamp),
                    UnreadCount = g.Count(m => m.ReceiverId == userId && (m.IsRead == false))

                })
                .ToListAsync();
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            // 2. Map and apply ToLocalTime AFTER fetching
            var threads = rawThreads.Select(rt => new GetChatMessageThreadsResponseDto
            {
                ConversationPartnerId = rt.ConversationPartnerId,
                LastMessage = rt.LastMessage,
                LastAttachmentUrl = rt.LastAttachmentUrl,
                CreatedDate = rt.CreatedDate,
                TimeStamp = TimeZoneInfo.ConvertTimeFromUtc(rt.CreatedDate, indiaTimeZone).ToString("hh:mm tt"),
                UnreadCount = rt.UnreadCount
            }).ToList();

            // 3. Add conversation partner info
            foreach (var thread in threads)
            {
                var userInfo = await _userManager.FindByIdAsync(thread.ConversationPartnerId);
                if (userInfo == null)
                    continue;

                var roles = await _userManager.GetRolesAsync(userInfo);
                var role = roles.FirstOrDefault() ?? "Unknown";

                thread.CoversationPartnerName = string.Join(" ", new[] { userInfo.FirstName, userInfo.MiddleName, userInfo.LastName }
     .Where(name => !string.IsNullOrWhiteSpace(name)));

                thread.ConversationPartnerImage = string.IsNullOrEmpty(userInfo.ProfileImageName)
                    ? null
                    : $"{requestScheme}://{requestHost}/Uploads/profile/{userInfo.ProfileImageName}";

                thread.LastAttachmentUrl = string.IsNullOrEmpty(thread.LastAttachmentUrl)
                    ? null
                    : $"{requestScheme}://{requestHost}/{thread.LastAttachmentUrl}";

                thread.ConversationPartnerRole = role;
                // 👇 If the role is Parent, cast and set Relationship
                if (role == "Parent" && userInfo is Parent parentUser)
                {
                    thread.Relationship = (int)parentUser.Relationship;
                }
            }

            // 4. Group by role
            var grouped = threads
                .GroupBy(t => t.ConversationPartnerRole)
                .OrderBy(g => g.Key == "Parent" ? 0 : g.Key == "Admin" ? 1 : 2)
                .Select(g => new GroupedChatThreadDto
                {
                    Role = g.Key,
                    Threads = g.OrderByDescending(t => t.CreatedDate).ToList()
                })
                .ToList();

            return grouped;
        }

        public async Task<List<GetMessagesByThreadResponseDto>> GetMessagesByThreadAsync(string user1Id, string user2Id, string requestScheme, string requestHost)
        {
            var user1 = await _userManager.FindByIdAsync(user1Id);

            if (user1 == null)
            {
                throw new KeyNotFoundException("User 1 not found");
            }
            var user2 = await _userManager.FindByIdAsync(user2Id);

            if (user2 == null)
            {
                throw new KeyNotFoundException("User 2 not found");
            }

            var allMessages = await _context.ChatMessages
            .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) || (m.SenderId == user2Id && m.ReceiverId == user1Id))
            .OrderBy(m => m.Timestamp) // DB-side ordering
            .ToListAsync();
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            // Map and convert timestamp to local

            var messages = allMessages.Select(g =>
            {
                // Fix DateTimeKind
                var timestamp = g.Timestamp.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(g.Timestamp, DateTimeKind.Utc)
                    : g.Timestamp;

                // Convert to IST
                var formattedTime = TimeZoneInfo.ConvertTime(timestamp, indiaTimeZone);

                return new GetMessagesByThreadResponseDto
                {
                    ChatId = g.Id,
                    SenderId = g.SenderId,
                    ReceiverId = g.ReceiverId,
                    Message = g.Message,
                    TimeStamp = formattedTime,
                    AttachmentUrl = g.Attachments
                };
            })
  .OrderBy(m => m.TimeStamp) // ✅ sort again after conversion
  .ToList();
            foreach (var message in messages)
            {
                // Build AttachmentURL from attachmentName
                message.AttachmentUrl = string.IsNullOrEmpty(message.AttachmentUrl) ? null : $"{requestScheme}://{requestHost}/{"Uploads"}/{GetAttachmentPath(message.ChatId)}/{message.AttachmentUrl}";

                // Fill Sender Profile Information
                var senderUserInformation = GetUserDetails(message.SenderId, user1, user2);
                message.SenderName = senderUserInformation.FirstName + " " + senderUserInformation.MiddleName + " " + senderUserInformation.LastName;
                message.SenderImage = string.IsNullOrEmpty(senderUserInformation.ProfileImageName) ? null : $"{requestScheme}://{requestHost}/Uploads/profile/{senderUserInformation.ProfileImageName}";

                // Fill Receiver Profile Information
                var receiverUserInformation = GetUserDetails(message.ReceiverId, user1, user2);
                message.ReceiverName = receiverUserInformation.FirstName + " " + receiverUserInformation.MiddleName + " " + receiverUserInformation.LastName;
                message.ReceiverImage = string.IsNullOrEmpty(receiverUserInformation.ProfileImageName) ? null : $"{requestScheme}://{requestHost}/Uploads/profile/{receiverUserInformation.ProfileImageName}";
            }

            return messages;
        }

        public async Task<SentChatMessageResponseDto> SentChatMessageAsync(SentChatMessageRequestDto sentChatMessageRequestDto)
        {
            var sender = await _userManager.FindByIdAsync(sentChatMessageRequestDto.SenderId);
            if (sender == null)
                throw new KeyNotFoundException("Sender not found");

            var receiver = await _userManager.FindByIdAsync(sentChatMessageRequestDto.ReceiverId);
            if (receiver == null)
                throw new KeyNotFoundException("Receiver not found");

            if (receiver.DesignationId.HasValue)
            {
                var designation = await _context.Designations
                    .FirstOrDefaultAsync(d => d.DesignationId == receiver.DesignationId);

                if (designation != null && designation.Name.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                {
                    if (receiver.IsDeleted)
                        throw new InvalidOperationException("Message cannot be sent. The teacher account is deleted.");

                    if (receiver.Status != UserStatus.Active)
                        throw new InvalidOperationException("Message cannot be sent. The teacher account is not active.");
                }
            }
            // Ensure either message or attachment is provided
            if (string.IsNullOrWhiteSpace(sentChatMessageRequestDto.Message) && sentChatMessageRequestDto.AttachmentFile == null)
                throw new KeyNotFoundException("Either message content or an attachment is required");

            var chatMessage = new ChatMessage
            {
                SenderId = sentChatMessageRequestDto.SenderId,
                ReceiverId = sentChatMessageRequestDto.ReceiverId,
                Message = sentChatMessageRequestDto.Message
            };

            await _context.ChatMessages.AddAsync(chatMessage);
            await _context.SaveChangesAsync();

            // Save attachment if provided
            if (sentChatMessageRequestDto.AttachmentFile != null)
            {
                string[] allowedFileExtensions = [".jpg", ".jpeg", ".png", ".docx", ".pdf"];
                string imageFolderName = GetAttachmentPath(chatMessage.Id);

                string createdImageName = await _fileService.SaveFileAsync(
                    sentChatMessageRequestDto.AttachmentFile,
                    allowedFileExtensions,
                    imageFolderName);

                if (createdImageName != null)
                {
                    chatMessage.Attachments = createdImageName;
                    await _context.SaveChangesAsync();
                }
            }

            // Handle notifications
            var senderRoles = await _userManager.GetRolesAsync(sender);
            var receiverRoles = await _userManager.GetRolesAsync(receiver);

            string notificationName;
            string targetUserType;

            if (senderRoles.Contains("Parent", StringComparer.OrdinalIgnoreCase))
            {
                // Parent sending to teacher
                notificationName = "New Message From Parent";
                targetUserType = "Teacher";
            }
            else if (senderRoles.Contains("teacher_academic_admin", StringComparer.OrdinalIgnoreCase) &&
         receiverRoles.Contains("teacher_academic_admin", StringComparer.OrdinalIgnoreCase))
            {
                // ✅ Teacher sending to another teacher
                notificationName = "New Message From Teacher/Admin";
                targetUserType = "Teacher";
            }
            else
            {
                // Teacher or Admin sending to parent
                notificationName = "New Message From Teacher/Admin";
                targetUserType = "Parent";
            }

            var schoolId = sender?.SchoolId ?? receiver?.SchoolId;

            var notifControls = await _context.Notificationcontrols
    .Include(n => n.NotificationChannels)
    .Where(n => n.Enable == true &&
                n.NotificationName.Trim().ToLower() == notificationName.ToLower() &&
                n.SchoolId == schoolId)
    .ToListAsync();

            var notifControl = notifControls.FirstOrDefault();
            if (notifControl != null)
            {
                var tableChannels = notifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals(targetUserType, StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();

                bool sendPush = tableChannels.Contains("pushnotification");
                bool saveToDb = tableChannels.Contains("notification");
                Console.WriteLine($"NotificationName: {notificationName}");
                Console.WriteLine($"TargetUserType: {targetUserType}");
                Console.WriteLine($"TableChannels: {string.Join(", ", tableChannels)}");
                Console.WriteLine($"saveToDb: {saveToDb}, sendPush: {sendPush}");


                string senderFullName = string.Join(" ", new[] { sender.FirstName, sender.MiddleName, sender.LastName }
                    .Where(p => !string.IsNullOrWhiteSpace(p)));

                string messageText = $"You have a new message from {senderFullName}";

                // Save DB notification
                if (saveToDb)
                {
                    if (targetUserType == "Parent")
                    {
                        await _notificationService.SaveParentNotificationsAsync(
                            new List<string> { receiver.Id },
                            "New Chat Message",
                            messageText,
                            sender.Id
                        );
                    }
                    else if (targetUserType == "Teacher")
                    {
                        int? studentId = null;

                        // Only try to get student if sender is a parent
                        if (senderRoles.Contains("Parent", StringComparer.OrdinalIgnoreCase))
                        {
                            var student = await _context.ParentStudents
                                .FirstOrDefaultAsync(s => s.ParentId == sender.Id);
                            studentId = student?.StudentId;
                        }


                        //  Save teacher notifications
                        await _notificationService.SaveTeacherNotificationsAsync(
                            new List<string> { receiver.Id },
                            "New Chat Message",
                            messageText,
                            sender.Id,
                            studentId
                        );
                    }
                }

                // Send Push Notification
                if (sendPush)
                {
                    if (targetUserType == "Parent")
                    {
                        var playerIds = await _context.UserDevices
                        .Where(d => d.UserId == receiver.Id)
                        .Select(d => d.DeviceId)
                        .ToListAsync();

                        await _pushService.SendPushNotificationAsync(
                            "New Chat Message",
                            messageText,
                            playerIds
                        );
                    }


                    else if (targetUserType == "Teacher")
                    {
                        //  Send push to teachers
                        var teacherPlayerIds = await _context.UserDevices
                            .Where(d => d.UserId == receiver.Id)
                            .Select(d => d.DeviceId)
                            .ToListAsync();

                        await _pushService.SendPushNotificationTeacherAsync(
                            "New Chat Message",
                            messageText,
                            teacherPlayerIds
                        );
                    }
                }
            }


            // Prepare response DTO
            var messageDto = new SentChatMessageResponseDto
            {
                Id = chatMessage.Id,
                SenderId = chatMessage.SenderId,
                ReceiverId = chatMessage.ReceiverId,
                Message = chatMessage.Message,
                Attachment = chatMessage.Attachments,
            };

            return messageDto;
        }
        private Applicationuser GetUserDetails(string userId, Applicationuser user1, Applicationuser user2)
        {
            if (userId == user1.Id)
            {
                return user1;
            }
            else
            {
                return user2;
            }
        }

        public string GetAttachmentPath(int messageId)
        {
            string baseFolder = "ChatAttachments";

            return $"{baseFolder}/{messageId}";
        }
        public async Task<List<ChatMessage>> MarkMessagesAsReadAsync(string senderId, string receiverId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.SenderId == senderId && m.ReceiverId == receiverId && m.IsRead == false)
                .ToListAsync();

            if (!messages.Any()) return new List<ChatMessage>();

            foreach (var message in messages)
            {
                message.IsRead = true;
            }

            await _context.SaveChangesAsync();
            return messages;
        }
        public async Task<int> GetUnreadMessageCountAsync(string userId)
        {
            return await _context.ChatMessages
                .Where(m => m.ReceiverId == userId && m.IsRead == false)
                .CountAsync();
        }

        public async Task<List<ChatMessage>> SendBroadcastMessageAsync(BroadcastChatMessageDto dto)
        {
            var roleUsers = await _context.Users
                .Where(u => _context.UserRoles
                    .Any(ur => ur.UserId == u.Id &&
                               dto.RoleNames.Contains(_context.Roles
                                   .Where(r => r.Id == ur.RoleId)
                                   .Select(r => r.Name)
                                   .FirstOrDefault())))
                .ToListAsync();

            var messages = new List<ChatMessage>();

            foreach (var user in roleUsers)
            {
                var chatMessage = new ChatMessage
                {
                    SenderId = dto.SenderId,
                    ReceiverId = user.Id,
                    Message = dto.Message,
                    Timestamp = DateTime.UtcNow,
                    IsRead = false
                };



                _context.ChatMessages.Add(chatMessage);
                messages.Add(chatMessage);
            }

            await _context.SaveChangesAsync();
            return messages;
        }

        public async Task<bool> IsUserAvailableAsync(string userId, DateTime currentTime)
        {
            var availability = await _context.ChatUserAvailability
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (availability == null) return true;

            // Check if today is allowed
            if (!string.IsNullOrEmpty(availability.Days))
            {
                var days = availability.Days.Split(',').Select(d => d.Trim());
                if (!days.Contains(currentTime.DayOfWeek.ToString(), StringComparer.OrdinalIgnoreCase))
                    return false;
            }

            var now = currentTime.TimeOfDay;
            var from = availability.FromTime;
            var to = availability.ToTime;

            bool isAvailable;

            if (from <= to)
            {
                // Normal case (same day)
                isAvailable = now >= from && now <= to;
            }
            else
            {
                // Overnight case (e.g. 23:00 → 02:00)
                isAvailable = now >= from || now <= to;
            }

            return isAvailable;
        }

        public async Task<List<Applicationuser>> GetUsersByRolesAsync(List<string> roleNames)
        {
            var usersInRoles = new List<Applicationuser>();

            foreach (var role in roleNames)
            {
                var users = await _userManager.GetUsersInRoleAsync(role);
                usersInRoles.AddRange(users);
            }

            // Remove duplicates (same user in multiple roles)
            return usersInRoles.DistinctBy(u => u.Id).ToList();
        }

        public async Task<List<ChatMessageResponseDTO>> GetTeacherChatSummaryAsync(string teacherId, int classId, int divisionId)
        {
            var isallocated = await _context.TeacherAllocations
                .AnyAsync(t => t.TeacherId == teacherId && t.ClassId == classId && t.DivisionId == divisionId);
            if (!isallocated)
                throw new KeyNotFoundException("Teacher is not allocated to the provided class and division.");
            // 2. Get studentIds in class/division
            var students = await _context.Students.Where(s => s.ClassId == classId && s.DivisionId == divisionId)
                .Select(s => s.StudentId).ToListAsync();
            // 3. Get parentIds linked to those students
            var parentIds = await _context.ParentStudents.Where(ps => students.Contains(ps.StudentId))
                .Select(ps => ps.ParentId)
        .Distinct()
        .ToListAsync();
            // 4. Fetch only messages from these parents to the teacher
            var messages = await _context.ChatMessages
                .Where(m => m.ReceiverId == teacherId && parentIds.Contains(m.SenderId))
                .GroupBy(m => m.SenderId)
                .Select(g => new ChatMessageResponseDTO
                {
                    senderId = g.Key,
                    SenderName = g.First().Sender.FirstName + " " + g.First().Sender.LastName,
                    ProfileImage = g.First().Sender.ProfileImageName,
                    LastMessage = g.OrderByDescending(x => x.Timestamp).First().Message,
                    LastMessageTime = g.OrderByDescending(x => x.Timestamp).First().Timestamp,
                    UnreadCount = g.Count(x => x.IsRead == false)
                })
                .OrderByDescending(m => m.LastMessageTime)
                .ToListAsync();

            return messages;
        }

        public async Task<List<GetChatMessageCountResponseDto>> GetChatMessageCountAsync(GetChatMessageCountRequestDto request)
        {
            var receiverId = request.ReceiverId;
            var senderIds = request.SenderIds;

            // Fetch all relevant messages in one query
            var messages = await _context.ChatMessages
                .Where(m => senderIds.Contains(m.SenderId)
                    && m.ReceiverId == receiverId
                    && m.IsRead == false)
                .ToListAsync();

            // Group counts per sender
            var result = senderIds.Select(senderId => new GetChatMessageCountResponseDto
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                MessageCount = messages.Count(m =>
                    (m.SenderId == senderId && m.ReceiverId == receiverId) ||
                    (m.SenderId == receiverId && m.ReceiverId == senderId))
            }).ToList();

            return result;
        }

        public async Task<IEnumerable<UserChatSummaryDTO>> GetAllUsersWithChatSummaryAsync(string currentUserId, int schoolId)
        {
            // 1️⃣ Get current user role
            var currentUserRole = await _context.UserRoles
                .Where(ur => ur.UserId == currentUserId)
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                .FirstOrDefaultAsync();

            currentUserRole = currentUserRole?.ToLower() ?? string.Empty;

            // 2️⃣ Roles to always include
            var alwaysIncludeRoles = new HashSet<string>
    {
        "teacher_academic_admin",
        "it_head",
        "hrms_admin",
        "library_admin",
        "super_admin"
    };

            // 3️⃣ Get teacher allocations (classes/divisions)
            var teacherAllocations = await _context.TeacherAllocations
                .Where(ta => ta.TeacherId == currentUserId && ta.SchoolId == schoolId)
                .Select(ta => new { ta.ClassId, ta.DivisionId })
                .ToListAsync();

            var teacherClassIds = teacherAllocations.Select(x => x.ClassId).Distinct().ToList();
            var teacherDivisionIds = teacherAllocations.Select(x => x.DivisionId).Distinct().ToList();

            // 4️⃣ Get all users with their roles
            var allUsersWithRoles = await (
     from u in _context.Users
     where u.SchoolId == schoolId && u.Id != currentUserId && !u.IsDeleted
     join ur in _context.UserRoles on u.Id equals ur.UserId
     join r in _context.Roles on ur.RoleId equals r.Id
     select new
     {
         u.Id,
         StudentFullName = (u.FirstName + " " + u.LastName).Trim(), // ✅ add same field name
         u.FirstName,
         u.LastName,
         u.ProfileImageName,
         StudentProfileImage = (string?)null, // ✅ add this line
         RoleName = r.Name.ToLower()
     }
 ).AsNoTracking().ToListAsync();


            var userIds = allUsersWithRoles.Select(u => u.Id).ToList();

            // 5️⃣ Get parents of students in teacher's classes/divisions
            // 5️⃣ Get parents of students in teacher's classes/divisions
            // 5️⃣ Get parents of students in teacher's classes/divisions with login enabled
            var parentUsers = await (
     from ps in _context.ParentStudents
     join s in _context.Students on ps.StudentId equals s.StudentId
     join p in _context.Parents on ps.ParentId equals p.Id
     where s.ClassId.HasValue && s.DivisionId.HasValue
           && teacherClassIds.Contains(s.ClassId.Value)
           && teacherDivisionIds.Contains(s.DivisionId.Value)
           && !p.IsDeleted
           && p.isParentLoginRequired == true
     select new
     {
         p.Id,
         StudentFullName = (s.FirstName + " " + s.LastName).Trim(),
         p.FirstName,
         p.LastName,
         ProfileImageName = p.ProfileImageName,          // parent image
         StudentProfileImage = s.ProfileImageName,  // ✅ student image
         RoleName = "parent"
     }
 ).Distinct().ToListAsync();


            // Combine all users
            // 🧩 Combine all users and remove duplicates by user ID
            var combinedUsers = allUsersWithRoles.Concat(parentUsers)
                .GroupBy(u => u.Id)
                .Select(g => g.OrderBy(u =>
                {
                    // ✅ give parent-with-student higher priority (they have StudentProfileImage not null)
                    if (u.RoleName == "parent" && u.StudentProfileImage != null)
                        return 0;
                    // Optional: assign priority if user has multiple roles
                    return u.RoleName switch
                    {
                        "super_admin" => 1,
                        "it_head" => 2,
                        "hrms_admin" => 3,
                        "library_admin" => 4,
                        "teacher_academic_admin" => 5,
                        "parent" => 6,
                        _ => 99
                    };
                }).First())
                .ToList();


            // 6️⃣ Get last messages
            var lastMessages = await _context.ChatMessages
                .Where(cm =>
                    (cm.SenderId == currentUserId && combinedUsers.Select(u => u.Id).Contains(cm.ReceiverId)) ||
                    (cm.ReceiverId == currentUserId && combinedUsers.Select(u => u.Id).Contains(cm.SenderId)))
                .GroupBy(cm => cm.SenderId == currentUserId ? cm.ReceiverId : cm.SenderId)
                .Select(g => g.OrderByDescending(cm => cm.Timestamp).FirstOrDefault())
                .ToListAsync();
            var lastMessageDict = lastMessages.ToDictionary(
     m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId,
     m => m
 );

            // 7️⃣ Get unread counts
            var unreadCounts = await _context.ChatMessages
                .Where(cm => cm.ReceiverId == currentUserId && (cm.IsRead == false || cm.IsRead == null) && combinedUsers.Select(u => u.Id).Contains(cm.SenderId))
                .GroupBy(cm => cm.SenderId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync();

            var unreadDict = unreadCounts.ToDictionary(x => x.UserId, x => x.Count);

            // 8️⃣ Build final result with local timestamp conversion (IST)
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var result = combinedUsers
                .Where(u =>
                {
                    var role = u.RoleName;
                    // Always include admin roles and parents
                    return alwaysIncludeRoles.Contains(role) || role == "parent";
                })
                .Select(u =>
                {
                    lastMessageDict.TryGetValue(u.Id, out var lastMsg);
                    unreadDict.TryGetValue(u.Id, out int unread);

                    DateTime? localTime = null;
                    if (lastMsg != null)
                    {
                        localTime = TimeZoneInfo.ConvertTimeFromUtc(lastMsg.Timestamp, indiaTimeZone);
                    }

                    return new UserChatSummaryDTO
                    {
                        UserId = u.Id,
                        // Name = $"{u.FirstName} {u.LastName}".Trim(),
                        Name = u.RoleName == "parent"
        ? u.StudentFullName  // ✅ show student name for parents
        : $"{u.FirstName} {u.LastName}".Trim(), // normal for others
                        Role = u.RoleName,
                        ProfileImage = u.RoleName == "parent"
        ? (!string.IsNullOrEmpty(u.StudentProfileImage)
            ? u.StudentProfileImage   // ✅ show student's image
            : (!string.IsNullOrEmpty(u.ProfileImageName)
                ? u.ProfileImageName   // fallback to parent's own image
                : "default.png"))
        : (!string.IsNullOrEmpty(u.ProfileImageName)
            ? $"/Uploads/profile/{u.ProfileImageName}"
            : "default.png"),
                        LastMessage = lastMsg?.Message,
                        LastMessageTimestamp = localTime,
                        UnreadCount = unread
                    };

                })
    // Sort by latest message first, then by name as fallback
    .OrderByDescending(u => u.LastMessageTimestamp)
    .ThenBy(u => u.Name)
    .ToList();

            return result;
        }
        public async Task<IEnumerable<UserChatSummaryDTO>> GetAllAdminChatsAsync(string currentUserId, int schoolId)
        {
            // 1️⃣ Define the admin roles to include
            var adminRoles = new HashSet<string>
    {
        "super_admin",
        "it_head",
        "hrms_admin",
        "library_admin",
        "transport_admin"
    };

            // 2️⃣ Get all admin users (excluding current user)
            var adminsRaw = await (
                from u in _context.Users
                join ur in _context.UserRoles on u.Id equals ur.UserId
                join r in _context.Roles on ur.RoleId equals r.Id
                where u.SchoolId == schoolId
                      && !u.IsDeleted
                      && u.Id != currentUserId
                      && adminRoles.Contains(r.Name.ToLower())
                select new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    u.ProfileImageName,
                    RoleName = r.Name.ToLower()
                }
            ).AsNoTracking().ToListAsync();

            // 🧩 Remove duplicates (users with multiple roles)
            var admins = adminsRaw
                .GroupBy(a => a.Id)
                .Select(g => g.OrderBy(a =>
                {
                    // Priority order (super_admin highest)
                    return a.RoleName switch
                    {
                        "super_admin" => 1,
                        "it_head" => 2,
                        "hrms_admin" => 3,
                        "library_admin" => 4,
                        "transport_admin" => 5,
                        _ => 99
                    };
                }).First())
                .ToList();

            var adminIds = admins.Select(a => a.Id).ToList();

            // 3️⃣ Get last messages for each admin with current user
            var lastMessages = await _context.ChatMessages
                .Where(cm =>
                    (cm.SenderId == currentUserId && adminIds.Contains(cm.ReceiverId)) ||
                    (cm.ReceiverId == currentUserId && adminIds.Contains(cm.SenderId)))
                .GroupBy(cm => cm.SenderId == currentUserId ? cm.ReceiverId : cm.SenderId)
                .Select(g => g.OrderByDescending(cm => cm.Timestamp).FirstOrDefault())
                .ToListAsync();

            var lastMessageDict = lastMessages.ToDictionary(
                m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId,
                m => m
            );

            // 4️⃣ Get unread message counts per admin
            var unreadCounts = await _context.ChatMessages
                .Where(cm => cm.ReceiverId == currentUserId
                             && (cm.IsRead == false || cm.IsRead == null)
                             && adminIds.Contains(cm.SenderId))
                .GroupBy(cm => cm.SenderId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync();

            var unreadDict = unreadCounts.ToDictionary(x => x.UserId, x => x.Count);

            // 5️⃣ Build final result (sorted by latest message)
            var result = admins.Select(u =>
            {
                lastMessageDict.TryGetValue(u.Id, out var lastMsg);
                unreadDict.TryGetValue(u.Id, out int unread);

                DateTime? localTime = null;
                if (lastMsg != null)
                {
                    // Convert to India time (optional)
                    var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    localTime = TimeZoneInfo.ConvertTimeFromUtc(lastMsg.Timestamp, indiaTimeZone);
                }

                return new UserChatSummaryDTO
                {
                    UserId = u.Id,
                    Name = $"{u.FirstName} {u.LastName}".Trim(),
                    Role = u.RoleName,
                    ProfileImage = string.IsNullOrEmpty(u.ProfileImageName)
                        ? "/Uploads/profile/default.png"
                        : $"/Uploads/profile/{u.ProfileImageName}",
                    LastMessage = lastMsg?.Message,
                    LastMessageTimestamp = localTime,
                    UnreadCount = unread
                };
            })
            .OrderByDescending(u => u.LastMessageTimestamp ?? DateTime.MinValue)
            .ToList();

            return result;
        }
        public async Task<IEnumerable<UserChatSummaryDTO>> GetTeacherClassParentsChatSummaryAsync(string currentUserId, int schoolId)
        {
            // 1️⃣ Get AssignTeacher classes/divisions (class teacher)
            var assignTeacherClasses = await _context.Assignteachers
                .Where(a => a.teacher_id == currentUserId && a.SchoolId == schoolId)
                .Select(a => new { ClassId = a.class_id, DivisionId = a.div_id })
                .ToListAsync();

            // 2️⃣ Get TeacherAllocations classes/divisions (subject teacher)
            var teacherAllocations = await _context.TeacherAllocations
                .Where(ta => ta.TeacherId == currentUserId && ta.SchoolId == schoolId)
                .Select(ta => new { ClassId = ta.ClassId, DivisionId = ta.DivisionId })
                .ToListAsync();

            // 3️⃣ Merge both lists & remove duplicates based on ClassId + DivisionId
            var combinedClasses = assignTeacherClasses
                .Concat(teacherAllocations)
                .DistinctBy(x => new { x.ClassId, x.DivisionId })
                .ToList();

            if (!combinedClasses.Any())
                return new List<UserChatSummaryDTO>();

            var classIds = combinedClasses.Select(x => x.ClassId).Distinct().ToList();
            var divisionIds = combinedClasses.Select(x => x.DivisionId).Distinct().ToList();

            // 4️⃣ Get parents of students in those class/div combinations (only login-enabled)
            var parentUsers = await (
                from ps in _context.ParentStudents
                join s in _context.Students on ps.StudentId equals s.StudentId
                join p in _context.Parents on ps.ParentId equals p.Id
                where s.ClassId.HasValue && s.DivisionId.HasValue
                      && classIds.Contains(s.ClassId.Value)
                      && divisionIds.Contains(s.DivisionId.Value)
                      && !p.IsDeleted
                      && p.isParentLoginRequired == true
                select new
                {
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    studentName=(s.FirstName+" "+s.LastName).Trim(),
                    studentimage=(s.ProfileImageName),
                    p.ProfileImageName,
                    RoleName = "parent"
                }
            )
            .Distinct()
            .ToListAsync();

            if (!parentUsers.Any())
                return new List<UserChatSummaryDTO>();

            var parentIds = parentUsers.Select(p => p.Id).Distinct().ToList();

            // 5️⃣ Get latest message (sent by either teacher or parent)
            var lastMessages = await _context.ChatMessages
                .Where(cm =>
                    (parentIds.Contains(cm.SenderId) && cm.ReceiverId == currentUserId) ||
                    (parentIds.Contains(cm.ReceiverId) && cm.SenderId == currentUserId))
                .GroupBy(cm => parentIds.Contains(cm.SenderId) ? cm.SenderId : cm.ReceiverId)
                .Select(g => g.OrderByDescending(cm => cm.Timestamp).FirstOrDefault())
                .ToListAsync();

            var lastMessageDict = lastMessages.ToDictionary(
                m => parentIds.Contains(m.SenderId) ? m.SenderId : m.ReceiverId,
                m => m
            );

            // 6️⃣ Get unread message counts
            var unreadCounts = await _context.ChatMessages
                .Where(cm => cm.ReceiverId == currentUserId && (cm.IsRead == false || cm.IsRead == null) && parentIds.Contains(cm.SenderId))
                .GroupBy(cm => cm.SenderId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync();

            var unreadDict = unreadCounts.ToDictionary(x => x.UserId, x => x.Count);

            // 7️⃣ Convert timestamps to IST and build DTO
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var result = parentUsers
                .GroupBy(u => u.Id)
                .Select(g =>
                {
                    var u = g.First();
                    lastMessageDict.TryGetValue(u.Id, out var lastMsg);
                    unreadDict.TryGetValue(u.Id, out int unread);

                    DateTime? localTime = null;
                    if (lastMsg != null)
                    {
                        localTime = TimeZoneInfo.ConvertTimeFromUtc(lastMsg.Timestamp, indiaTimeZone);
                    }

                    return new UserChatSummaryDTO
                    {
                        UserId = u.Id,
                       // Name = $"{u.FirstName} {u.LastName}".Trim(),(((((as per front end asked .  here student name is appended for perticular parent)))
                        Name= u.studentName,
                        Role = u.RoleName,
                        ProfileImage = string.IsNullOrEmpty(u.studentimage)
                            ? "/Uploads/profile/default.png"
                            : u.studentimage,
                        LastMessage = lastMsg?.Message,
                        LastMessageTimestamp = localTime,
                        UnreadCount = unread
                    };
                })
                .OrderByDescending(u => u.LastMessageTimestamp ?? DateTime.MinValue)
                .ToList();

            return result;
        }

        public async Task<IEnumerable<UserChatSummaryDTO>> GetAllTeachersChatSummaryAsync(string currentUserId, int schoolId, int? departmentId = null)
        {
            // 1️⃣ Get all teachers in the school (filter by department if provided)
            var teachersQuery =
                from u in _context.Users
                join ur in _context.UserRoles on u.Id equals ur.UserId
                join r in _context.Roles on ur.RoleId equals r.Id
                where u.SchoolId == schoolId
                      && r.Name.ToLower() == "teacher_academic_admin"
                      && u.Id != currentUserId
                      && !u.IsDeleted
                select new
                {
                    u.Id,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName,
                    u.ProfileImageName,
                    u.DepartmentId,
                    RoleName = r.Name.ToLower()
                };

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                teachersQuery = teachersQuery.Where(t => t.DepartmentId == departmentId.Value);
            }

            var teachers = await teachersQuery.Distinct().ToListAsync();

            if (!teachers.Any())
                return new List<UserChatSummaryDTO>();

            var teacherIds = teachers.Select(t => t.Id).ToList();

            // 2️⃣ Get latest message (sent by either teacher or current user)
            var lastMessages = await _context.ChatMessages
                .Where(cm =>
                    (teacherIds.Contains(cm.SenderId) && cm.ReceiverId == currentUserId) ||
                    (teacherIds.Contains(cm.ReceiverId) && cm.SenderId == currentUserId))
                .GroupBy(cm => teacherIds.Contains(cm.SenderId) ? cm.SenderId : cm.ReceiverId)
                .Select(g => g.OrderByDescending(cm => cm.Timestamp).FirstOrDefault())
                .ToListAsync();

            var lastMessageDict = lastMessages.ToDictionary(
                m => teacherIds.Contains(m.SenderId) ? m.SenderId : m.ReceiverId,
                m => m
            );

            // 3️⃣ Get unread message counts
            var unreadCounts = await _context.ChatMessages
                .Where(cm => cm.ReceiverId == currentUserId && (cm.IsRead == false || cm.IsRead == null) && teacherIds.Contains(cm.SenderId))
                .GroupBy(cm => cm.SenderId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync();

            var unreadDict = unreadCounts.ToDictionary(x => x.UserId, x => x.Count);

            // 4️⃣ Convert timestamps to IST and build DTO
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var result = teachers
                .GroupBy(t => t.Id)
                .Select(g =>
                {
                    var t = g.First();
                    lastMessageDict.TryGetValue(t.Id, out var lastMsg);
                    unreadDict.TryGetValue(t.Id, out int unread);

                    DateTime? localTime = null;
                    if (lastMsg != null)
                    {
                        localTime = TimeZoneInfo.ConvertTimeFromUtc(lastMsg.Timestamp, indiaTimeZone);
                    }
                    string fullName = string.Join(" ", new[] { t.FirstName, t.MiddleName, t.LastName }
                .Where(n => !string.IsNullOrWhiteSpace(n)));

                    return new UserChatSummaryDTO
                    {
                        UserId = t.Id,
                        Name = fullName,
                        Role = t.RoleName,
                        ProfileImage = string.IsNullOrEmpty(t.ProfileImageName)
                            ? "/Uploads/profile/default.png"
                            : $"/Uploads/profile/{t.ProfileImageName}",
                        LastMessage = lastMsg?.Message,
                        LastMessageTimestamp = localTime,
                        UnreadCount = unread
                    };
                })
                .OrderByDescending(u => u.LastMessageTimestamp ?? DateTime.MinValue)
                .ToList();

            return result;
        }


    }
}





