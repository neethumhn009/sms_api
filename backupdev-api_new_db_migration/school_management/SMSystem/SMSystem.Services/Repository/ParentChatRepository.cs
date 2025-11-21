using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ParentChatDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class ParentChatRepository : IParentChatInterface
    {
        private readonly ApplicationDbContext _context;

        public ParentChatRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ParentChat> SendMessageAsync(ParentChat message)
        {
            await _context.ParentChatsHistory.AddAsync(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<IEnumerable<TeacherMessageResponseDTO>> GetMessagesForTeacherAsync(string teacherId, string requestScheme, string requestHost)
        {
            var allmessages = await _context.ParentChatsHistory
                .Join(_context.Parents,
                    pch => pch.ParentId,
                    p => p.Id,        // Primary key from AspNetUsers
                    (pch, p) => new    // Select the required fields
                    {
                        parentId = p.Id,
                        parent = p,
                        parentChatHistory = pch,
                        parentFullName = p.FirstName + " " + p.MiddleName + " " + p.LastName,
                        parentImage = string.IsNullOrEmpty(p.ProfileImageName) ? null : $"{requestScheme}://{requestHost}/{p.ProfileImageName}"
                    })
                .Where(m => m.parentChatHistory.TeacherId == teacherId)
                .GroupBy(i => i.parentId)
                .Select(group => new TeacherMessageResponseDTO
                {
                    TeacherId = teacherId,
                    ParentId = group.Key,
                    ParentFullName = group.First().parentFullName,
                    ParentImage = group.First().parentImage,
                    LatestMessage = group.Select(i => new MessageResponseDto
                    {
                        Content = i.parentChatHistory.Content,
                        AttachmentUrl = string.IsNullOrEmpty(i.parentChatHistory.AttachmentPath) ? null :
                    $"{requestScheme}://{requestHost}/uploads/ParentChatFiles/{i.parentChatHistory.AttachmentPath}",
                        TimeStamp = i.parentChatHistory.Timestamp
                    })
                    .OrderByDescending(x => x.TimeStamp)
                    .FirstOrDefault()
                })
                .ToListAsync();

            return allmessages;
        }

        public async Task<ParentTeacherMessagesReponseDto> GetParentTeacherMessagesAsync(string teacherId, string parentId, string requestScheme, string requestHost)
        {
            var parentDetails = await _context.Parents.Where(x => x.Id == parentId)
                .Select(x => new
                {
                    fullName = x.FirstName + " " + x.MiddleName + " " + x.LastName,
                    profileImage = string.IsNullOrEmpty(x.ProfileImageName) ? 
                                   null: $"{requestScheme}://{requestHost}/{x.ProfileImageName}"
                })
                .FirstAsync();

            var allmessages = await _context.ParentChatsHistory
                .Where(m => m.TeacherId == teacherId &&
                            m.ParentId == parentId)
                .Select(m => new MessageListDto
                {
                    Content = m.Content,
                    AttachmentUrl = string.IsNullOrEmpty(m.AttachmentPath) ? null :
                    $"{requestScheme}://{requestHost}/uploads/ParentChatFiles/{m.AttachmentPath}",
                    TimeStamp = m.Timestamp
                })
                .OrderByDescending(x => x.TimeStamp)
                .ToListAsync();

            var chatHistory = new ParentTeacherMessagesReponseDto
            {
                TeacherId = teacherId,
                ParentId = parentId,
                ParentFullName = parentDetails.fullName,
                ParentImage = parentDetails.profileImage,
                MessageList = allmessages
            };

            return chatHistory;
        }
    }
}
