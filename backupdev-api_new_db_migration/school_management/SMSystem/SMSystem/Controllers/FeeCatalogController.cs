using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.FeeCatalogDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeCatalogController : ControllerBase
    {
        private readonly IFeeCatalog _feeCatalog;
        public FeeCatalogController(IFeeCatalog feeCatalog)
        {
            _feeCatalog = feeCatalog;
        }

        [HttpGet("fee-catalogs/{schoolId}")]
        public async Task<IActionResult> GetFeeCatalogs(int schoolId)
        {
            try
            {
                var feeCatalogs = await _feeCatalog.GetFeeCatalogsAsync(schoolId);
                return Ok(feeCatalogs);
            }
            catch (Exception ex)
            {
                return Ok(new { message = ex.Message });
            }
        }

        [HttpGet("fee-catalog-deatails/{feeCatalogId}")]
        public async Task<IActionResult> GetFeeCatalogDetails(int feeCatalogId)
        {
            try
            {
                var feeCatalog = await _feeCatalog.GetFeeCatalogDetailsAsync(feeCatalogId);
                return Ok(feeCatalog);
            }
            catch (Exception ex)
            {
                return Ok(new { message = ex.Message });
            }
        }

        [HttpPost("create-fee-catalog")]
        public async Task<IActionResult> CreateFeeCatalog([FromBody] CreateFeeCatalogDto createFeeCatalogDto)
        {
            try
            {
                var feeCatalog = await _feeCatalog.CreateFeeCatalogAsync(createFeeCatalogDto);
                var response = new
                {
                    feeCatalog.Id,
                    feeCatalog.Title,
                    feeCatalog.MinimumDistanceRange,
                    feeCatalog.MaximumDistanceRange,
                    feeCatalog.Fee
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("update-fee-catalog/{feeCatalogId}")]
        public async Task<IActionResult> UpdateFeeCatalog([FromRoute] int feeCatalogId, [FromBody] UpdateFeeCatalogDto updateFeeCatalogDto)
        {
            try
            {
                var feeCatalog = await _feeCatalog.UpdateFeeCatalogAsync(feeCatalogId, updateFeeCatalogDto);
                var response = new
                {
                    feeCatalog.Id,
                    feeCatalog.Title,
                    feeCatalog.MinimumDistanceRange,
                    feeCatalog.MaximumDistanceRange,
                    feeCatalog.Fee
                };
                return Ok(feeCatalog);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message }); ;
            }
        }

        [HttpDelete("delete-fee-catalog/{feeCatalogId}")]
        public async Task<IActionResult> DeleteFeeCatalog(int feeCatalogId)
        {
            try
            {
                var result = await _feeCatalog.DeleteFeeCatalogAsync(feeCatalogId);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
