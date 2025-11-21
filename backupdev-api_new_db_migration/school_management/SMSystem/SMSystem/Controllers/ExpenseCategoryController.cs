using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.ExpenseCategoryDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseCategoryController : ControllerBase
    {
        private readonly IExpenseCategoryRepository _repository;
        private readonly AcademicYearInterface _academicYearInterface;
        private readonly ISchool _schoolInterface;

        public ExpenseCategoryController(IExpenseCategoryRepository repository,
            AcademicYearInterface academicYearInterface,
            ISchool schoolInterface)
        {
            _repository = repository;
            _academicYearInterface = academicYearInterface;
            _schoolInterface = schoolInterface;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(CreateExpenseCategoryRequest request)
        {
            var academicYear = await _academicYearInterface.GetAcademicYearByIdAsync(request.AcademicYearId);
            if (academicYear == null) // Check for null instead of trying to convert to bool
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic Year with ID {request.AcademicYearId} not found."
                });
            }
            var school = await _schoolInterface.GetSchoolDetails(request.SchoolId);
            if (school == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $" School with ID {request.SchoolId} not found."
                });
            }

            if (await _repository.ExistsByNameWithYearAsync(request.CategoryName, request.AcademicYearId))
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Category '{request.CategoryName}' already exists."
                });
            }



            var entity = ExpenseCategoryMapper.ToEntity(request);
            var created = await _repository.AddAsync(entity);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Category created successfully.",
                data = ExpenseCategoryMapper.ToCreateResponse(created)
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery, Required] int schoolId,
            [FromQuery] ExpenseCategoryFilter filter = null)
        {
            var entities = await _repository.GetAllAsync(schoolId,filter);
            return Ok(ExpenseCategoryMapper.ToDtoList(entities));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(UpdateExpenseCategoryRequest request)
        {
            if (request.Id <= 0)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Category with Id {request.Id} not found."
                });
            }

            // Check if category exists in DB
            var existingCategory = await _repository.GetByIdAsync(request.Id);
            if (existingCategory == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Category with Id {request.Id} not found."
                });
            }
            var academicYear = await _academicYearInterface.GetAcademicYearByIdAsync(request.AcademicYearId);
            if (academicYear == null) 
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic Year with ID {request.AcademicYearId} not found."
                });
            }
            var school = await _schoolInterface.GetSchoolDetails(request.SchoolId);
            if (school == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $" School with ID {request.SchoolId} not found."
                });
            }


            if (await _repository.ExistsByNameAsync(request.CategoryName, request.AcademicYearId, request.Id))
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Category '{request.CategoryName}' already exists."
                });
            }

            // Update entity
            var entity = ExpenseCategoryMapper.ToEntity(request);
            var updated = await _repository.UpdateAsync(entity);

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Category updated successfully.",
                data = ExpenseCategoryMapper.ToDto(updated)
            });
        }



        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
            {
                return Ok(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Category with Id {id} not found."
                });
            }

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Category deleted successfully."
            });
        }

    }
}
