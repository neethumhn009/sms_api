using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ChatUserAvailabilityDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class ChatUserAvailabilityService : IChatUserAvailabilityService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;

        public ChatUserAvailabilityService(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<ChatUserAvailabilityResponseDto> AddAvailabilityAsync(ChatUserAvailabilityCreateDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            // Optional: Validate role exists or user belongs to role

            // Convert Days list to CSV string for storage (empty if null)
            string daysCsv = dto.Days != null && dto.Days.Any() ? string.Join(',', dto.Days) : string.Empty;

            var availability = new ChatUserAvailability
            {
                UserId = dto.UserId,
                RoleName = dto.RoleName,
                Days = daysCsv,
                FromTime = dto.FromTime,
                ToTime = dto.ToTime
            };

            _context.ChatUserAvailability.Add(availability);
            await _context.SaveChangesAsync();

            return new ChatUserAvailabilityResponseDto
            {
                Id = availability.Id,
                UserId = availability.UserId,
                RoleName = availability.RoleName,
                Days = string.IsNullOrEmpty(daysCsv) ? new List<string>() : daysCsv.Split(',').ToList(),
                FromTime = availability.FromTime,
                ToTime = availability.ToTime
            };
        }

        public async Task<List<ChatUserAvailabilityResponseDto>> GetAvailabilityByUserAsync(string userId)
        {
            var availabilities = await _context.ChatUserAvailability
                .Where(x => x.UserId == userId)
                .ToListAsync();

            return availabilities.Select(a => new ChatUserAvailabilityResponseDto
            {
                Id = a.Id,
                UserId = a.UserId,
                RoleName = a.RoleName,
                Days = string.IsNullOrEmpty(a.Days) ? new List<string>() : a.Days.Split(',').ToList(),
                FromTime = a.FromTime,
                ToTime = a.ToTime
            }).ToList();
        }
        public async Task<ChatUserAvailabilityResponseDto> UpdateAvailabilityAsync(ChatUserAvailabilityUpdateDto dto)
        {
            var availability = await _context.ChatUserAvailability.FindAsync(dto.Id);
            if (availability == null)
                throw new KeyNotFoundException("Availability record not found.");

            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            availability.RoleName = dto.RoleName;
            availability.Days = dto.Days != null ? string.Join(',', dto.Days) : string.Empty;
            availability.FromTime = dto.FromTime;
            availability.ToTime = dto.ToTime;

            await _context.SaveChangesAsync();

            return new ChatUserAvailabilityResponseDto
            {
                Id = availability.Id,
                UserId = availability.UserId,
                RoleName = availability.RoleName,
                Days = string.IsNullOrEmpty(availability.Days) ? new List<string>() : availability.Days.Split(',').ToList(),
                FromTime = availability.FromTime,
                ToTime = availability.ToTime
            };
        }

    }


}
