using SMSystem.Entity.ModelDTO.NoticeDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class NoticeMapper
    {
        public static GetNoticeDTO ToGetNotice(this Notice notice)
        {
            return new GetNoticeDTO
            {
                NoticeId= notice.NoticeId,
                Title = notice.Title,
                Date = notice.Date,
                Message = notice.Message,
                StartTime = notice.StartTime,
                EndTime = notice.EndTime,

                Recipients = notice.NoticeRecipients.Select(nr => new RecipientDTO
                {
                    RecipientTypeId = nr.RoleId,
                    RecipientTypeName = nr.RoleName
                }).ToList(),

                Classes = notice.NoticeClasses.Select(nc => new ClassDTO
                {
                    ClassId = nc.ClassId,
                    ClassName = nc.ClassName
                }).ToList(),

                SchoolId = notice.SchoolId,
                AcademicYearId = notice.AcademicYearId
                
            };
        }

        public static Notice ToCreateNotice(this CreateNoticeDTO noticeDto)
        {
            return new Notice
            {
                Title = noticeDto.Title,
                Date = noticeDto.Date,
                //Recipient = noticeDto.Recipient,
                Message = noticeDto.Message,
                SchoolId = noticeDto.SchoolId,
                AcademicYearId = noticeDto.AcademicYearId
            };

        }

    }
}
