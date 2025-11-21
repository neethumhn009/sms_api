
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminBroadcastMessageDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Common.Exceptions;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class AdminBroadcastMessageRepository : IAdminBroadcastMessageRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<Applicationuser> _userManager;

        public AdminBroadcastMessageRepository(ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<string> AddMessageAsync(AdminBroadcastMessage message, CancellationToken cancellationToken)
        {

            var userExists = await _userManager.FindByIdAsync(message.SentBy);
            if (userExists == null)
                throw new UnauthorizedAccessException("Unauthorized to send message");

            var schoolExists = await _context.Schools.FirstOrDefaultAsync(s => s.Id == userExists.SchoolId);
            if (schoolExists == null)
                throw new UnauthorizedAccessException("Unauthorized to send message");

            var roleExists = await _roleManager.FindByIdAsync(message.ReceiverRoleId);
            if (roleExists == null)
                throw new NoDataFoundException("The given group not exists");

            await _context.AdminBroadcastMessageSet.AddAsync(message, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return "Message sent successfully";
        }

        public async Task<IEnumerable<AdminBroadcastMessageResponseDto>> GetMessagesForRoleAsync(string roleId, string schoolId, CancellationToken cancellationToken)
        {
            return await _context.AdminBroadcastMessageSet
                .Where(m => m.ReceiverRoleId == roleId && m.SchoolId == schoolId)
                .OrderByDescending(m => m.SentAt)
                .Select(m => new AdminBroadcastMessageResponseDto
                {
                    Id = m.Id,
                    Message = m.Message,
                    SentBy = m.SentBy,
                    Time = m.SentAt
                            .ToLocalTime()
                            .ToString("h:mm tt", CultureInfo.InvariantCulture)
                })
                .ToListAsync(cancellationToken);
        }
    }
}