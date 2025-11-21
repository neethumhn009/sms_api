using DocumentFormat.OpenXml.VariantTypes;
using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;

using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.ModelDTO.LiveClassDTO;
using SMSystem.Entity.ModelDTO.LiveClassTeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class LiveClassTeacherMapper
    {
        public static GetLiveClassTeacherDTO ToGetLiveClassTeacher(this LiveClassTeacher liveClassTeacher)
        {
            return new GetLiveClassTeacherDTO
            {
                LiveClassTeacherId = liveClassTeacher.LiveClassTeacherId,
                schoolId = liveClassTeacher.schoolId ?? 0,
                academicyearId = liveClassTeacher.academicyearId ?? 0,
                ClassId = liveClassTeacher.ClassId,
                className=liveClassTeacher?.Class?.Name ,
                divisionId = liveClassTeacher.DivisionId,
                divisionName= liveClassTeacher?.Division?.Name ,

                MeetingTitle = liveClassTeacher.MeetingTitle,
                MeetingPassword = liveClassTeacher.MeetingPassword,
                TeacherId = liveClassTeacher.TeacherId,
                MeetingPlatform = liveClassTeacher.MeetingPlatform,
                
                
                MeetingDate = liveClassTeacher.MeetingDate ?? default,
                //MeetingsTime = liveClassTeacher.MeetTime,
                MeetingLink = liveClassTeacher.MeetingLink,
                Description = liveClassTeacher.Description,
                //Participants = liveClassTeacher.LiveClassparticipants?.Select(ec => new participantsInfodto
                //{
                //    liveclassparticipantId = ec.liveclassparticipantsId,
                //    studentid = ec.studentid,
                //    studentName = ec.Student?.FirstName ?? "Name Not Available",
                //}).ToList() ?? new List<participantsInfodto>(),


            };

        }
        public static List<GetLiveClassTeacherDTO> ToGetmeetingList(this List<LiveClassTeacher> meetings)
        {
            return meetings.Select(liveClassTeacher => liveClassTeacher.ToGetLiveClassTeacher()).ToList();
        }

        public static LiveClassTeacher ToCreateLiveClassTeacher(this CreateLiveClassTeacherDTO dto)
        {
            return new LiveClassTeacher
            {
                schoolId = dto.schoolId,
                academicyearId = dto.academicyearId,
                MeetingTitle = dto.MeetingTitle,
                MeetingPassword = dto.MeetingPassword,
                ClassId = dto.ClassId,
                DivisionId = dto.DivisionId,
                TeacherId = dto.TeacherId,
                MeetingPlatform = dto.MeetingPlatform,
                
                MeetingDate = dto.MeetingDate,
                //MeetTime = dto.MeetingsTime,
                MeetingLink = dto.MeetingLink,
                Description = dto.Description,
               
            };
        }
        public static teachermeet ToLiveClassTeacherDTO(LiveClassTeacher liveClassTeacher)
        {
            return new teachermeet
            {
                LiveClassTeacherId = liveClassTeacher.LiveClassTeacherId,
                SchoolId = liveClassTeacher.schoolId ?? 0,
                AcademicYearId = liveClassTeacher.academicyearId ?? 0,
                MeetingTitle = liveClassTeacher.MeetingTitle,
                MeetingPassword = liveClassTeacher.MeetingPassword,
                MeetingPlatform = liveClassTeacher.MeetingPlatform,
               
                MeetingDate = liveClassTeacher.MeetingDate,
                //MeetingsTime = liveClassTeacher.MeetTime,
                MeetingLink = liveClassTeacher.MeetingLink,
                Description = liveClassTeacher.Description,
                Participants = liveClassTeacher.LiveClassparticipants.Select(p => new LiveClassParticipantDTO
                {
                    LiveClassParticipantId = p.liveclassparticipantsId,
                    StudentId = p.studentid,
                    StudentName = $"{p.Student.FirstName} {(!string.IsNullOrEmpty(p.Student.MiddelName) ? p.Student.MiddelName + " " : "")}{p.Student.LastName}"
                }).ToList()
            };

        }
    }
}