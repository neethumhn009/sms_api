using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.EventDto;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class EventRepository: EventInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public EventRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<Event> CreateEventAsync(Event _Event)
        {
            await _context.Event.AddAsync(_Event);
            await _context.SaveChangesAsync();
            return _Event;
        }

        public async Task<Event?> DeleteEventAsync(int id)
        {
            var sub = await _context.Event.FirstOrDefaultAsync(c => c.EventId == id);
            if (sub is null) return null;

            _context.Event.Remove(sub);
            await _context.SaveChangesAsync();
            return sub;

        }

        public async Task<List<Event>> GetAllAsync(int schoolId, DateOnly? startDate = null, DateOnly? endDate = null)
        {
            var query = _context.Event.Where(c => c.SchoolId == schoolId).AsQueryable();

            // Apply date range filter if provided
            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(e => e.Date >= startDate.Value && e.Date <= endDate.Value);
            }
            else if (startDate.HasValue)
            {
                query = query.Where(e => e.Date >= startDate.Value);
            }
            else if (endDate.HasValue)
            {
                query = query.Where(e => e.Date <= endDate.Value);
            }

            return await query.ToListAsync();
        }



        public async Task<Event?> GetEventByIdAsync(int id)
        {
            var sub = await _context.Event.FirstOrDefaultAsync(c => c.EventId == id);

            if (sub == null) return null;

            return sub;

        }

        public async Task<Event?> UpdateEventAsync(int id, Event _Event)
        {
            var sub = await _context.Event.FirstOrDefaultAsync(c => c.EventId == id);
            if (sub is null) return null;
            sub.Title = _Event.Title;
            sub.Date = _Event.Date;
            sub.Time = _Event.Time;
            sub.EndTime = _Event.EndTime;
            sub.Description = _Event.Description;

            await _context.SaveChangesAsync();

            return sub;

        }
        public async Task<IEnumerable<Event>> GetUpcomingEventsAsync(int schoolId, DateOnly currentDate, int limit)
        {
            return await _context.Event
                .Where(e => e.SchoolId == schoolId && e.Date >= currentDate)
                .OrderBy(e => e.Date)
                .Take(limit)
                .ToListAsync();
        }
        public async Task<EventCountDTO> GetActiveEventCountAsync(int schoolId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var count = await _context.Event
                .Where(e => e.Date >= today&&e.SchoolId==schoolId)
                .CountAsync();

            return new EventCountDTO { ActiveEventCount = count };
        }
        public async Task<List<EventDTO>> GetEventsBySchoolIdAsync(int schoolId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var events = await _context.Event
                .Where(e => e.SchoolId == schoolId)
                .ToListAsync();

            var eventList = events.Select(e => new EventDTO
            {
                Title = e.Title,
                Description = e.Description,
                Date = e.Date,
                Time = e.Time.ToString("hh:mm tt") ,
                EndTime = e.EndTime.HasValue ? e.EndTime.Value.ToString("hh:mm tt") : null,
                Status = e.Date >= today ? "Upcoming" : "Completed"
            }).ToList();

            return eventList;
        }

    }
}

