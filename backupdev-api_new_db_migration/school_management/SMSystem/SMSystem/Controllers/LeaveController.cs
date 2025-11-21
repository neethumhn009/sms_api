using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.LeaveDTO;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LeaveController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly LeaveInterface _leaveinterface;
        private readonly IFileService _fileService;

        public LeaveController(ApplicationDbContext context, LeaveInterface leaveinterface, IFileService fileService)
        {
            _context = context;
            _leaveinterface = leaveinterface;
            _fileService = fileService;

        }
        [HttpPost("create-leave")]
        public async Task<IActionResult> createleave([FromForm] CreateleaveDTO leavedto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                string? docFileName = null;

                if (leavedto.Documents != null)
                {
                    // Check file size
                    if (leavedto.Documents.Length > 5 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "File size should not exceed 5 MB" });
                    }

                    // Validate file extensions
                    string[] allowedExtensions = { ".pdf", };
                    if (!IsValidFileExtension(leavedto.Documents.FileName, allowedExtensions))
                    {
                        return BadRequest(new { message = "Invalid file type. Allowed types are: " + string.Join(", ", allowedExtensions) });
                    }

                    string documentFolderName = $"Documents/{leavedto.LeaveCategory}";
                    var savedTask = await _fileService.SaveFileAsync(leavedto.Documents, allowedExtensions, documentFolderName);
                    docFileName = $"/Uploads/{documentFolderName}/{savedTask}";
                }

                // Convert DTO and assign the optional document path
                var convertedleave = leavedto.ToCreateleaveDTO();
                convertedleave.Documents = docFileName;

                // Create the leave record
                var newleave = await _leaveinterface.CreateLeaveAsync(convertedleave);

                if (newleave == null)
                {
                    // Return Conflict status if the assignment already exists
                    return Conflict(new { message = "Please check the field" });
                }

                return Ok(newleave.ToGetleaveDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        private bool IsValidFileExtension(string fileName, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        [HttpGet("get-all-leavesofstudents-byclassanddivision/{classId:int}/{divisionId:int}/{schoolId:int}/{academicyearId:int}")]
        public async Task<IActionResult> Getleavesofstudentsbyclass(int classId, int divisionId,int schoolId,int academicyearId)
        {
            var leavest = await _leaveinterface.GetLeavesByClassDivisionAsync(classId, divisionId,schoolId,academicyearId);
            if (leavest == null || !leavest.Any())
            {
                return NotFound(new { Message = $"No leaves found for ClassId {classId} and DivisionId {divisionId}." });
            }

            // Passing data as with custom response
            var leaveModel = leavestudentMapper.ToLeavestudentdto(leavest);
            return Ok(leaveModel);
        }

        [HttpGet("get-all-leavesofstudents-ofclassteacher/{teacherId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> GetLeavesByTeacher(string teacherId,int schoolId,int academicyearId)
        {
            var leaves = await _leaveinterface.GetLeavesByTeacherIdAsync(teacherId,schoolId,academicyearId);

            if (leaves == null || !leaves.Any())
            {
                return NotFound(new { Message = $"No leaves found for the class and division assigned to TeacherId {teacherId}." });
            }

            // Calculate total count for metadata (optional, if needed)
           
            var teacherName = _context.Teacher.FirstOrDefault(t => t.Id == teacherId)?.FirstName ?? "N/A";

            // Passing data to the mapper (without pagination)
            var leaveResponseModel = leaveteacherMapper.Toteacherleavedto(leaves, teacherId, teacherName);
            return Ok(leaveResponseModel);
        }


        [HttpPut("accept-leavebyteacher/{leaveId}")]
        public async Task<IActionResult> Acceptleave(int leaveId, CreateLeavestatus leavstadto)
        {
            var leaveDTO = leavstadto.TocreateleavestatusDTO();

            var leavesta = await _leaveinterface.AcceptLeaveAsync(leaveId, leaveDTO);

            if (leavesta is null) return NoContent();

            return Ok(leavesta.ToGetleaveDTO());
        }
        /*  [HttpGet("all-leaves")]
       public async Task<IActionResult> GetAllLeaves()
       {
           var leaves = await _leaveinterface.GetAllLeavesAsync();
           return Ok(leaves);
       }*/

        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetLeaveById(int id)
        //{
        //    var leave = await _leaveinterface.GetLeaveByIdAsync(id);
        //    if (leave == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(leave);
        //}

        [HttpPut("update-leave/{leaveId:int}")]
        public async Task<IActionResult> UpdateLeave([FromRoute] int leaveId, [FromForm] UpdateLeaveDTO updateLeaveDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Check if any document is larger than 5 MB
            if ((updateLeaveDto.Documents != null && updateLeaveDto.Documents.Length > 5 * 1024 * 1024))
                
                return StatusCode(StatusCodes.Status400BadRequest, new { message = "File size should not exceed 5 MB" });
            


            //if (Request.Form.Files.Count <= 0) return BadRequest("File Not Found");
            var leaveModel = updateLeaveDto.ToUpateLeaveDTO();


            if (updateLeaveDto.Documents != null)
            {
                string[] allowedExtentions = [".jpg", ".jpeg", ".png"];
                string DocumentfolderName = $"Documents/{updateLeaveDto.LeaveCategory}";
                var savedTask = await _fileService.SaveFileAsync(updateLeaveDto.Documents, allowedExtentions, DocumentfolderName);
                leaveModel.Documents = $"/Uploads/{DocumentfolderName}/{savedTask}";
            }
            var leaves = await _leaveinterface.UpdateLeaveAsync(leaveId,leaveModel);
            if (leaves is null) return NotFound(new { message = "No data found" });
            return Ok(leaves.ToGetleaveDTO());


        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeave(int id)
        {
            var deletedLeave = await _leaveinterface.DeleteLeaveAsync(id);
            if (deletedLeave == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(deletedLeave);
        }

        [HttpGet("getstudentleaveby-studentid/{studentId}")]
        public async Task<IActionResult> GetLeaveAsync(int studentId)
        {
            var studentLeaveDto = await _leaveinterface.GetLeavesByStudentIdAsync(studentId);

            if (studentLeaveDto == null)
            {
                return NotFound(new { message = "Student not found or no leaves available." });
            }

            var studentallresponse = studentleaveMapper.ToStudentleavedto(studentLeaveDto);

            return Ok(studentallresponse);
        }

        [HttpGet("search-leaves")]
        public async Task<IActionResult> SearchLeaves([FromQuery] DateOnly startDate, [FromQuery] DateOnly endDate, [FromQuery] string? leaveCategory)
        {
            if (endDate < startDate)
            {
                return BadRequest(new { message = "EndDate cannot be earlier than StartDate." });
            }

            var leaves = await _leaveinterface.SearchLeavesAsync(startDate, endDate, leaveCategory);

            if (leaves == null || !leaves.Any())
            {
                return NotFound(new { message = "No leaves found for the given criteria." });
            }

            var leaveDtos = leavestudentsearchMapper.ToLeavestudentsearchdto(leaves); 

            return Ok(leaveDtos);
        }

    }

}

