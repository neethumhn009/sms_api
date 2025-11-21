using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.MedicalHistoryDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalHistoryController : ControllerBase
    {
        private readonly IMedicalHistory _medicalHistory;
        public MedicalHistoryController(IMedicalHistory medicalHistory)
        {
            _medicalHistory = medicalHistory;
        }

        [HttpGet("get-student-medical-history/{studentId:int}")]
        public async Task<IActionResult> GetMedicalHistoryAsync([FromRoute] int studentId)
        {
            var medicalHistory = await _medicalHistory.GetStudentMedicalHistoryAsync(studentId);

            if (medicalHistory == null || !medicalHistory.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            var response = medicalHistory.Select(mh => new
            {    medicalhistoryId=mh.Id, 
                ConditionName = mh.ConditionName,
                MedicalReport = mh.MedicalReport,
                PersonalRecommendationNeed = mh.is_personal_recommendation_need,
                CurrentStatus = mh.CurrentStatus

            });
            return Ok(response);
        }


        [HttpPost("add-student-medical-history/{studentId:int}")]
        public async Task<IActionResult> AddMedicalHistoryAsync([FromRoute] int studentId, [FromBody] CreateMedicalHistory medicalHistory)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var convertedMedicalHistory = medicalHistory.ToCreateMedicalHistory();

            var DbMedicalHistory = await _medicalHistory.CreateMedcalHistory(studentId, convertedMedicalHistory);

            if (DbMedicalHistory == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var response = new
            {
                Id = DbMedicalHistory.Id,
                ConditionName = DbMedicalHistory.ConditionName,
                MedicalReport = DbMedicalHistory.MedicalReport,
                PersonalRecommendationNeed = DbMedicalHistory.is_personal_recommendation_need,
                CurrentStatus = DbMedicalHistory.CurrentStatus
            };
            return Ok(response);
        }

        [HttpPut("edit-student-medical-history/{medicalHistoryId:int}")]
        public async Task<IActionResult> EditMedicalHistoryAsync([FromRoute] int medicalHistoryId, [FromBody] UpdateMedicalHistory medicalHistory)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var convertedMedicalHistory = medicalHistory.ToUpdateMedicalHistory();

            var DbMedicalHistory = await _medicalHistory.UpdateMedcalHistory(medicalHistoryId, convertedMedicalHistory);

            if (DbMedicalHistory == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var response = new
            {
                Id = DbMedicalHistory.Id,
                ConditionName = DbMedicalHistory.ConditionName,
                MedicalReport = DbMedicalHistory.MedicalReport,
                PersonalRecommendationNeed = DbMedicalHistory.is_personal_recommendation_need,
                CurrentStatus = DbMedicalHistory.CurrentStatus
            };
            return Ok(response);
        }
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteMedicalHistory( int id)
        {
            try
            {
                var result = await _medicalHistory.DeleteMedicalHistoryAsync(id);
                if (result == null)
                {
                    return NotFound(new { message = "Medical history entry not found." });
                }

                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
    }
}

