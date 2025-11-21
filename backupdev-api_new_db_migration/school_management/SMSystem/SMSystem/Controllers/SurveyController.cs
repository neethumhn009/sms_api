using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SurveyDto;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces.Account;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyController : ControllerBase
    {
        private readonly ISurveyInterface _surveyInterface;

        public SurveyController(ISurveyInterface surveyInterface)
        {
            _surveyInterface = surveyInterface;
        }

        [HttpGet("get-all-surveys/{schoolId:int}")]
        public async Task<IActionResult> GetSurveys(int schoolId)
        {
            var surveys = await _surveyInterface.GetAllSurveysAsync(schoolId);
            var surveyDTOs = surveys.Select(s => new GetSurveyDTO
            {
                SurveyId = s.SurveyId,
                Title = s.Title,
                Description = s.Description,
                CreatedDate = s.CreatedDate
            });

            return Ok(surveyDTOs);
        }

        [HttpPost("create-survey")]
        public async Task<IActionResult> CreateSurvey([FromBody] CreateSurveyDTO surveyDto)
        {
            var survey = new Survey
            {
                Title = surveyDto.Title,
                Description = surveyDto.Description,
                SchoolId = surveyDto.SchoolId
            };

            var createdSurvey = await _surveyInterface.CreateSurveyAsync(survey);
            return Ok(new GetSurveyDTO
            {
                SurveyId = createdSurvey.SurveyId,
                Title = createdSurvey.Title,
                Description = createdSurvey.Description,
                CreatedDate = createdSurvey.CreatedDate
            });
        }
    }
}
