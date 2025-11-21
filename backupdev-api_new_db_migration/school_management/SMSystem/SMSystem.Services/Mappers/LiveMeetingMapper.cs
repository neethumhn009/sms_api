using Microsoft.AspNetCore.Http.HttpResults;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.ModelDTO.LiveMeetingDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.LiveMeeting;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMSystem.Services.Mappers
{
    public static class LiveMeetingMapper
    {

        public static GetLiveMeetingDTO ToGetLiveMeeting(this LiveMeeting liveMeeting)
        {
            // Validate input
            if (liveMeeting == null)
            {
                throw new ArgumentNullException(nameof(liveMeeting));
            }

            // Create and return GetLiveMeetingDTO from LiveMeeting
            var participants = liveMeeting.MeetingParticipants?
       .Select(p => new GetMeetingParticipantsDTO
       {
           Id = p.Id,
           // StaffIds = p.StaffIds ?? new List<string>(),
           TeacherIds = liveMeeting.IncludeTeachers ? (p.TeacherIds ?? new List<string>()) : new List<string>(),
           ParentIds = liveMeeting.IncludeParents ? (p.ParentIds ?? new List<string>()) : new List<string>(),

       }).ToList() ?? new List<GetMeetingParticipantsDTO>();

            return new GetLiveMeetingDTO
            {
                IncludeTeachers= liveMeeting.IncludeTeachers,
                IncludeParents= liveMeeting.IncludeParents,
                ClassId = liveMeeting.ClassId,
                ClassName = liveMeeting.Class?.Name ?? "Unknown",
                DivisionId = liveMeeting.DivisionId,
                DivisionName = liveMeeting.Division?.Name ?? "Unknown",
                MeetingId = liveMeeting.MeetingId,
                Title = liveMeeting.Title,
                Date = liveMeeting.Date,
                StartTime = liveMeeting.StartTime,
                EndTime = liveMeeting.EndTime,
                CreatedBy = liveMeeting.CreatedBy,
                MeetingStatus = liveMeeting.MeetingStatus,
                MeetingLink = liveMeeting.MeetingLink,
                SchoolId = liveMeeting.SchoolId,
                AcademicYearId = liveMeeting.AcademicYearId,
                Participants = participants,
                
            };     
    
        }

        // Maps CreateLiveMeetingDTO to LiveMeeting
        public static LiveMeeting ToCreateLiveMeeting(this CreateLiveMeetingDTO liveMeetingDTO)
        {
            // Validate input
            if (liveMeetingDTO == null)
            {
                throw new ArgumentNullException(nameof(liveMeetingDTO));
            }

            return new LiveMeeting
            {    IncludeTeachers= liveMeetingDTO.IncludeTeachers,
                IncludeParents = liveMeetingDTO.IncludeParents,
                ClassId = liveMeetingDTO.ClassId,
                DivisionId = liveMeetingDTO.DivisionId,
                Title = liveMeetingDTO.Title,
                Date = liveMeetingDTO.Date,
                StartTime = liveMeetingDTO.StartTime,
                EndTime = liveMeetingDTO.EndTime,
                CreatedBy = liveMeetingDTO.CreatedBy,
                MeetingStatus = liveMeetingDTO.MeetingStatus,
                MeetingLink = liveMeetingDTO.MeetingLink,
               SchoolId = liveMeetingDTO.SchoolId,
               AcademicYearId = liveMeetingDTO.AcademicYearId,
              
            };
        }
        public static LiveMeeting ToCreateLiveMeeting(this CreateByClassLiveMeetingDTO liveMeetingDTO)
        {
            // Validate input
            if (liveMeetingDTO == null)
            {
                throw new ArgumentNullException(nameof(liveMeetingDTO));
            }

            return new LiveMeeting
            {
                IncludeTeachers = liveMeetingDTO.IncludeTeachers,
                IncludeParents = liveMeetingDTO.IncludeParents,
                Title = liveMeetingDTO.Title,
                Date = liveMeetingDTO.Date,
                StartTime = liveMeetingDTO.StartTime,
                EndTime = liveMeetingDTO.EndTime,
                CreatedBy = liveMeetingDTO.CreatedBy,
                MeetingStatus = liveMeetingDTO.MeetingStatus,
                MeetingLink = liveMeetingDTO.MeetingLink,
                SchoolId = liveMeetingDTO.SchoolId,
                AcademicYearId =liveMeetingDTO.AcademicYearId,
              
            };
        }
       
    }
}

    // Check if role is valid for selection



