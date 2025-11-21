using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.ExtraCurricularDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExtraCurricularController : ControllerBase
    {
        private readonly IExtraCurricular _extraCurricularInterface;
        public ExtraCurricularController(IExtraCurricular extraCurricularInterface)
        {
            _extraCurricularInterface = extraCurricularInterface;
        }

        [HttpGet("get-all-extracurricular/{schoolId:int}")]
        public async Task<IActionResult> GetExtracCurricular([FromRoute] int schoolId)
        {
            var extracurriculars = await _extraCurricularInterface.GetAllAsync(schoolId);
            var extraCurricularDTO = extracurriculars.Select(ec => ec.ToGetExtraCurricularDTO());
            return Ok(extraCurricularDTO);
        }

        [HttpGet("get-extracurricular-by-id/{Id:int}")]
        public async Task<IActionResult> GetExtracCurricularById([FromRoute] int Id)
        {
            var extracurriculars = await _extraCurricularInterface.GetExtraCurricularByIdAsync(Id);
            if (extracurriculars == null) return NotFound(new { message = "No data found" });
            return Ok(extracurriculars.ToGetExtraCurricularDTO());
        }

        [HttpPost("create-extracurricular")]
        public async Task<IActionResult> CreateExtraCurricular([FromBody] CreateExtraCurricular extraCurricularDTO)
        {
            var extraCurricularModel = extraCurricularDTO.ToCreateExtraCurricularDTO();
            await _extraCurricularInterface.CreateExtraCurricular(extraCurricularModel);
            return Ok(extraCurricularModel.ToGetExtraCurricularDTO());
        }

        [HttpPut("update-extracurricular/{Id:int}")]
        public async Task<IActionResult> UpdateExtraCurricular([FromRoute] int Id, [FromBody] CreateExtraCurricular extraCurricularDTO)
        {
            var extraCurricularModel = extraCurricularDTO.ToCreateExtraCurricularDTO();
            var updatedExtraCurricular = await _extraCurricularInterface.UpdateExtraCurricularAsync(Id, extraCurricularModel);
            if (updatedExtraCurricular is null) return NotFound(new { message = "No data found" });
            return Ok(updatedExtraCurricular.ToGetExtraCurricularDTO());
        }

        [HttpDelete("delete-extracurricular/{Id:int}")]
        public async Task<IActionResult> DeleteExtracCurricularById([FromRoute] int Id)
        {
            var extracurriculars = await _extraCurricularInterface.DeleteExtraCurricularByIdAsync(Id);
            if (extracurriculars == null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Data deleted!" });
        }

    }
}
