using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.ModelDTO.StudentTransportationDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class transportfeedbackrepository : Itransportfeedbackrepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserDeviceRepository> _logger;

        public transportfeedbackrepository(ApplicationDbContext context, ILogger<UserDeviceRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<TransportAdminfeedback> CreateFeedbackAsync(CreatetransportfeedbackDTO dto)
        {
            // Create main feedback record
            var feedback = new TransportAdminfeedback
            {
                transportadminId = dto.transportAdminId,
                transcategory = dto.transcategory,
                AcademicyearId = dto.AcademicyearId,
                SchoolId = dto.SchoolId,
                Message = dto.Message,
                CreatedDate = DateTime.UtcNow
            };

            _context.transportAdminfeedbacks.Add(feedback);
            await _context.SaveChangesAsync(); // Save once to get the feedback Id

            // Create recipient entries
            var recipients = dto.RecipientIds.Select(rid => new Transportfeedbackrecipients
            {
                RecipientId = rid,
                RoleId = dto.RecipientroleId,
                feedbackId = feedback.Id,
                IsRead = false
            }).ToList();

            _context.transportfeedbackrecipients.AddRange(recipients);
            await _context.SaveChangesAsync();

            feedback.Transportfeedbackrecipients = recipients;
            return feedback;
        }

        public async Task<List<UserByRoleDTO>> GetUsersByRoleIdAsync(string roleId)
        {
            var result = await (from userRole in _context.UserRoles
                                join user in _context.Users on userRole.UserId equals user.Id
                                join role in _context.Roles on userRole.RoleId equals role.Id
                                where userRole.RoleId == roleId && !user.IsDeleted
                                select new UserByRoleDTO
                                {
                                    UserId = user.Id,
                                    FullName = user.FirstName + " " + (user.LastName ?? ""),
                                    RoleName = role.Name
                                }).ToListAsync();

            return result;
        }
        public async Task<List<feedbackRoleDTO>> GetTransportRolesAsync()
        {
            var roles = await _context.Roles
          .Where(r =>
              (r.Name.ToLower().Contains("transport_driver") || r.Name.ToLower().Contains("transport_caretaker")) &&
              !r.Name.ToLower().Contains("transport_admin"))
          .ToListAsync();

            // Handle combined roles like 'transport_drivertransport_caretaker'
            var splitRoles = roles
                .SelectMany(r => r.Name
                    .Split(new[] { "transport_" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(rolePart => new feedbackRoleDTO
                    {
                        RoleId = r.Id,
                        RoleName = "transport_" + rolePart.Trim().ToLower()
                    }))
                .ToList();

            // Keep only driver and caretaker
            var filteredRoles = splitRoles
                .Where(r => r.RoleName.Equals("transport_driver", StringComparison.OrdinalIgnoreCase)
                         || r.RoleName.Equals("transport_caretaker", StringComparison.OrdinalIgnoreCase))
                .DistinctBy(r => r.RoleName)
                .ToList();

            return filteredRoles;
        }
    }


    }

