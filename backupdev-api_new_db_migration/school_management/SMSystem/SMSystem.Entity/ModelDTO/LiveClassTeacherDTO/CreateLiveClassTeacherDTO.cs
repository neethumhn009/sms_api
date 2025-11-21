using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SMSystem.Entity.CustomValidations;


namespace SMSystem.Entity.ModelDTO.LiveClassTeacherDTO
{
    public class CreateLiveClassTeacherDTO
    {
        [Required(ErrorMessage = "School is required.")]
        public int schoolId { get; set; }
        [Required(ErrorMessage = "AcademicYear is required.")]
        public int academicyearId { get; set; }
        [Required(ErrorMessage = "Meeting Title is required.")]
        [StringLength(50, ErrorMessage = "Meeting Title must be at most 50 characters long.")]
        [RegularExpression(@"^(?!^[0-9]+$)(?!^[^a-zA-Z]+$)[a-zA-Z0-9 ]+$",
       ErrorMessage = "Meeting Title must contain letters and can include numbers, but cannot be only numbers or special characters.")]
        [DefaultValue("Meeting Title")]
        public string? MeetingTitle { get; set; }
        [StringLength(20, ErrorMessage = "Meeting Password must be between 6 and 20 characters.")]
        [RegularExpression(@"^(?!^[0-9]+$)(?!^[^a-zA-Z]+$)(?=.*[a-zA-Z])(?=.*\d)[a-zA-Z0-9@#$%^&*!]{6,20}$",
   ErrorMessage = "Meeting Password must be 6-20 characters long, include at least one letter and one number, and can contain @#$%^&*! special characters.")]
        public string? MeetingPassword { get; set; }
        [Required(ErrorMessage = "Class is required.")]
        public int ClassId { get; set; }
        [Required(ErrorMessage = "Division is required.")]
        public int DivisionId { get; set; }
        [Required(ErrorMessage = " Teacher is required.")]
        public string TeacherId { get; set; }
        [Required(ErrorMessage = "Meeting platform is required.")]
        [RegularExpression(@"^(?i)(zoom|google\s*meet|microsoft\s*teams|cisco\s*webex|skype|goto\s*meeting|bluejeans|jitsi\s*meet|bigbluebutton|whereby|slack\s*huddles|zoho\s*meeting)$",
    ErrorMessage = "Meeting Platform must be 'Zoom', 'Google Meet','Skype' or Any other meeting platform.")]
        public string? MeetingPlatform { get; set; }
        //[Required(ErrorMessage = "subject is required.")]
        //public int? SubjectId { get; set; }
        //[Required(ErrorMessage = "Duration is required.")]
        //[StringLength(20, ErrorMessage = "Duration must be at most 20 characters long.")]
        //[RegularExpression(@"^(\d{1,2}h|\d{1,2} hour(?:s)?|\d{1,2}hour(?:s)?|\d{1,2} hour \d{1,2} minutes|\d{1,2}hour \d{1,2} minutes|\d{1,2}:\d{2})$",
        //ErrorMessage = "Duration must be like '2h', '2 hour', '3hour', '30 minutes', '4 hour 30 minutes', '02:00', '01:30'.")]
        
        //public string? duration { get; set; }
        [Required(ErrorMessage = "Meeting Date is required.")]
        [NoPastDateAttribute]
        [FutureDateWithinRange(60, ErrorMessage = "Meeting Date must be within 60 days from today.")]
        public DateOnly MeetingDate { get; set; }
        [Required(ErrorMessage = "Meeting Time is required.")]
        [DefaultValue("03:00:00")]

        public TimeOnly MeetingsTime { get; set; }
        [Required(ErrorMessage = "Meeting Link is required.")]
        [StringLength(255, ErrorMessage = "Meeting Link must be at most 255 characters long.")]
        [RegularExpression(@"^(https?:\/\/)?([\w\-]+\.)+[\w\-]+(\/[\w\-\.~:\/?#[\]@!$&'()*+,;=]*)?$",
       ErrorMessage = "Meeting Link must be a valid URL starting with http:// or https://")]
        [DefaultValue("https://meet.google.com/asw-asd-uyyy")]
        public string MeetingLink { get; set; }
        //[Required(ErrorMessage = "Meeting Description is required.")]
        [StringLength(250, ErrorMessage = "Description must be at most 250 characters long.")]
        [RegularExpression(@"^(?!^[0-9]+$)(?!^[^a-zA-Z]+$)[a-zA-Z0-9,.!?()'\""\s-]+$",
        ErrorMessage = "Description must contain letters and can include numbers, spaces, and basic punctuation but cannot be only numbers or special characters.")]
        [DefaultValue("Meeting scheduled to be")]
        public string Description { get; set; }
        }
    public class UpdateLiveClassStatusDTO
    {
        [Required(ErrorMessage = "LiveClassTeacherId is required.")]
        public int LiveClassTeacherId { get; set; }
        [Required(ErrorMessage = "Status is required.")]
        [EnumDataType(typeof(LiveClassStatus), ErrorMessage = "Invalid status value.")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public LiveClassStatus Status { get; set; }
    }

}
