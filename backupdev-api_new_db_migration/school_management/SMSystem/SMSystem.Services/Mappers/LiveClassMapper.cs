using SMSystem.Entity.ModelDTO.LiveClassDTO;
using SMSystem.Entity.Models;
using SMSystem.Mappers;

namespace SMSystem.Services.Mappers
{
    public static class LiveClassMapper
    {
        public static GetLiveClassDTO ToGetLiveClass(this LiveClass LiveClass)
        {
            var ClassData = LiveClass.Class != null ? new Class
            {
                ClassId = LiveClass.Class.ClassId,
                Name = LiveClass.Class.Name
            } : new Class { ClassId = 0, Name = "no Class assigned" };


            var DivisionData = LiveClass.Division is not null ? new Division
            {
                DivisionId = LiveClass.Division.DivisionId,
                Name = LiveClass.Division.Name
            } : new Division { DivisionId = 0, Name = "no Division assigned" };

            return new GetLiveClassDTO
            {
                LiveClassId = LiveClass.LiveClassId,
                Date = LiveClass.Date,
                MeetingTime = LiveClass.MeetingTime,
                MeetingLink = LiveClass.MeetingLink,
                Description = LiveClass.Description,
                Class = ClassData.ToGetClassesDTO(),
                Division = DivisionData.ToGetDivision(),
            };
        }

        public static LiveClass ToCreateLiveClass(this CreateLiveClassDTO LiveClassDto)
        {
            return new LiveClass
            {
                ClassId = LiveClassDto.ClassId,
                DivisionId = LiveClassDto.DivisionId,
                Date = LiveClassDto.Date,
                MeetingTime = LiveClassDto.MeetingTime,
                MeetingLink = LiveClassDto.MeetingLink,
                Description = LiveClassDto.Description,
            };
        }
    }
}
