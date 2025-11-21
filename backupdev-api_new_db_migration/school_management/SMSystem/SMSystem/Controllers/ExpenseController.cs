using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using SMSystem.Entity.ModelDTO.ExpenseDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repositories;
using SMSystem.Services.Service.FileServices;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseRepository _repository;
        private readonly AcademicYearInterface _academicYearInterface;
        private readonly ISchool _schoolInterface;
        private readonly IExpenseCategoryRepository _categoryRepository;
        private readonly IFileService _fileService;

        public ExpenseController(IExpenseRepository repository,IFileService fileService,
            AcademicYearInterface academicYearInterface,
            ISchool schoolInterface,
            IExpenseCategoryRepository expenseCategory)
        {
            _repository = repository;
            _fileService = fileService;
            _schoolInterface = schoolInterface;
            _categoryRepository = expenseCategory;
            _academicYearInterface = academicYearInterface;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromForm]CreateExpenseRequest request)
        {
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
            foreach (var d in request.ExpenseDetails)
            {
                var category = await _categoryRepository.GetByIdAsync(d.CategoryId);
                if (category == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        message = $"Category with ID {d.CategoryId} not found."
                    });
                }
            }

            var entity = ExpenseMapper.ToEntity(request);
            if (request.ReceiptFile != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                var folderName = "ExpenseReceipts";
                var savedFileName = await _fileService.SaveFileAsync(request.ReceiptFile, allowedExtensions, folderName);
                entity.ReceiptFile = $"/Uploads/{folderName}/{savedFileName}";
            }

            
            var created = await _repository.AddAsync(entity);


            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Expense created successfully.",
                data = ExpenseMapper.ToResponseDto(created)
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery, Required] int schoolId,
            [FromQuery] ExpenseFilter filter = null)
        {
            var entities = await _repository.GetAllAsync(schoolId,filter);
            return Ok(ExpenseMapper.ToDtoList(entities));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Expense with Id {id} not found."
                });
            }
            return Ok(ExpenseMapper.ToDto(entity));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromForm] UpdateExpenseRequest request)
        {
            if (request.Id <= 0)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Expense with Id {request.Id} not found."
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

            var existing = await _repository.GetByIdAsync(request.Id);
            if (existing == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Expense with Id {request.Id} not found."
                });
            }
           
            
            // Validate all categories exist before save
            foreach (var d in request.UpdateExpenseDetails)
            {
                var category = await _categoryRepository.GetByIdAsync(d.CategoryId);
                if (category == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        message = $"Category with ID {d.CategoryId} not found."
                    });
                }
            }

            // Handle receipt file update
            if (request.ReceiptFile != null)
            {
                // Delete old file if exists
                if (!string.IsNullOrEmpty(existing.ReceiptFile))
                {
                    await _fileService.DeleteFileAsync(existing.ReceiptFile);
                }

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                var folderName = "ExpenseReceipts";

                var savedFileName = await _fileService.SaveFileAsync(request.ReceiptFile, allowedExtensions, folderName);
                existing.ReceiptFile = $"/Uploads/{folderName}/{savedFileName}";
            }

            ExpenseMapper.UpdateEntity(existing, request);
            var updated = await _repository.UpdateAsync(existing, request.UpdateExpenseDetails);

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Expense updated successfully.",
                data = ExpenseMapper.ToResponseDto(updated)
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
                    message = $"Expense with Id {id} not found."
                });
            }

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Expense deleted successfully."
            });
        }
    }
}
