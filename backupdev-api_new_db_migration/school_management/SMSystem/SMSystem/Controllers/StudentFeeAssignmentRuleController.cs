using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.FeeAssignmentDTO;
using SMSystem.Entity.ModelDTO.StudentFeeAssignmentRuleDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentFeeAssignmentRuleController : ControllerBase
    {
        private readonly IStudentFeeAssignmentRuleRepository _repository;
        private readonly StudentInterface _studentRepository;
        private readonly IAcademicTermRepository _termRepository;
        private readonly IFeeCategoryRepository _feeCategoryRepository;

        public StudentFeeAssignmentRuleController(IStudentFeeAssignmentRuleRepository repository,
            StudentInterface studentRepository,
            IAcademicTermRepository termRepository,
            IFeeCategoryRepository feeCategoryRepository)
        {
            _repository = repository;
            _studentRepository = studentRepository;
            _termRepository = termRepository;
            _feeCategoryRepository = feeCategoryRepository;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Create([FromBody] StudentFeeAssignmentRuleRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate for duplicate Fee Category + Term
            if (request.FeeCategoryId.HasValue && request.Periods?.Any() == true)
            {
                var termId = request.Periods.First().TermId;
                if (termId.HasValue && await _repository.ExistsAsync(request.FeeCategoryId.Value, termId.Value))
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = $"A fee rule already exists for Fee Category {request.FeeCategoryId} and Term {termId.Value}."
                    });
                }
            }

            var entity = StudentFeeAssignmentRuleMapper.ToEntity(request);
            if (request.AssignmentApplicable == FeeAssignmentApplicable.AllStudents)
            {
                var students = await _studentRepository
                    .GetStudentsListByAcademicYearAsync(request.SchoolId, request.AcademicYearId);

                entity.StudentFeeAssignmentRuleStudents = students
                    .Select(s => new StudentFeeAssignmentRuleStudent { StudentId = s.StudentId })
                    .ToList();
            }

            // If Manual, FeeCategoryId must not be null
            if (request.AssignmentApplicable == FeeAssignmentApplicable.Manual)
            {
                if (!request.FeeCategoryId.HasValue)
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status422UnprocessableEntity,
                        message = "Fee Category ID is required for manual assignment."
                    });
                }
            }

            // Now safe to use .Value because null case is already handled
            var feeCategory = request.FeeCategoryId.HasValue
                ? await _feeCategoryRepository.GetByIdAsync(request.FeeCategoryId.Value)
                : null;

            // Additional validation for Manual
            if (request.AssignmentApplicable == FeeAssignmentApplicable.Manual)
            {
                if (feeCategory == null || !feeCategory.Optional)
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status422UnprocessableEntity,
                        message = "You have chosen manual assignment. Please select an optional fee category."
                    });
                }
            }

            var result = await _repository.AddAsync(entity);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student Fee Assignment Rule created successfully.",
                data = new { result.Id, result.FeeAssignmentRuleName }
            });
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll([FromQuery] GetFeeAssignmentRuleFilter ruleFilter)
        {
            if (ruleFilter.SchoolId <= 0 || ruleFilter.AcademicYearId <= 0)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = "SchoolId and AcademicYearId are required and must be greater than zero."
                });
            }

            var entities = await _repository.GetAllAsync(ruleFilter);
            var responseDtos = StudentFeeAssignmentRuleMapper.ToResponseDto(entities);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Fetched all student fee assignment rules successfully.",
                data = responseDtos
            });
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return NotFound(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Student Fee Assignment Rule with ID {id} not found."
                });
            }

            var responseDto = StudentFeeAssignmentRuleMapper.ToResponseDto(entity);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student Fee Assignment Rule fetched successfully.",
                data = responseDto
            });
        }


        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
            {
                return NotFound(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Student Fee Assignment Rule with ID {id} not found."
                });
            }

            if (entity.IsDeleted)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Student Fee Assignment Rule with ID {id} is already deleted."
                });
            }

            if (entity.Publish)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Published Fee Assignment Rules cannot be deleted."
                });
            }
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Student Fee Assignment Rule with ID {id} not found."
                });
            }

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student Fee Assignment Rule deleted successfully."
            });
        }

        [HttpPut("{id}/publish")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PublishAsync(int id)
        {
            try
            {
                var published = await _repository.PublishAsync(id);

                return Ok(new
                {
                    statusCode = StatusCodes.Status200OK,
                    message = "Student Fee Assignment Rule published successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                switch (ex.Message)
                {
                    case "NOT_FOUND":
                        return NotFound(new
                        {
                            statusCode = StatusCodes.Status404NotFound,
                            message = $"Student Fee Assignment Rule with ID {id} not found."
                        });

                    case "INACTIVE":
                        return UnprocessableEntity(new
                        {
                            statusCode = StatusCodes.Status422UnprocessableEntity,
                            message = "This rule is inactive and cannot be published."
                        });

                    case "ALREADY_PUBLISHED":
                        return Conflict(new
                        {
                            statusCode = StatusCodes.Status409Conflict,
                            message = "This rule has already been published and cannot be re-published."
                        });

                    default:
                        return Conflict(new
                        {
                            statusCode = StatusCodes.Status409Conflict,
                            message = "A conflict occurred while publishing the rule."
                        });
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    statusCode = StatusCodes.Status500InternalServerError,
                    message = "An unexpected error occurred while publishing the rule."
                });
            }
        }




        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromBody] StudentFeeAssignmentRuleUpdateDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate for duplicate Fee Category + Term
            if (request.FeeCategoryId.HasValue && request.Periods?.Any() == true)
            {
                var termId = request.Periods.First().TermId; // assuming only one period or using first for validation

                if (termId.HasValue &&
                    await _repository.ExistsAsync(request.FeeCategoryId.Value, termId.Value, request.Id))
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = $"A fee rule already exists for Fee Category '{request.FeeCategoryId}' and Term '{termId.Value}'."
                    });
                }
            }
            var feeCategory = await _feeCategoryRepository.GetByIdAsync(request.FeeCategoryId.Value);

            if (request.AssignmentApplicable == FeeAssignmentApplicable.Manual)
            {
                if (!request.FeeCategoryId.HasValue)
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status422UnprocessableEntity,
                        message = "Fee Category ID is required for manual assignment."
                    });
                }

                if (feeCategory == null || !feeCategory.Optional)
                {
                    return BadRequest(new
                    {
                        statusCode = StatusCodes.Status422UnprocessableEntity,
                        message = "You have chosen manual assignment. Please select an optional fee category."
                    });
                }
            }

            var result = await _repository.UpdateAsync(request);

            if (result == null)
                return NotFound(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = "Student Fee Assignment Rule not found."
                });

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student Fee Assignment Rule updated successfully.",
                data = new { result.Id, result.FeeAssignmentRuleName }
            });
        }


        [HttpPost("assign-students")]
        public async Task<IActionResult> AssignStudents([FromBody] AssignStudentsToRuleRequestDto request)
        {
            await _repository.AssignStudentsToRulesAsync(request);
            return Ok(new { message = "Students assigned successfully" });
        }

        [HttpPut("update-assign-students")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAssignedStudents([FromBody] UpdateAssignStudentsToRuleRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _repository.UpdateAssignStudentsToRulesAsync(request);

            return Ok(new { message = "Student assignments updated successfully" });
        }


        [HttpPost("copy-to-academic-year")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CopyToAcademicYear([FromBody] CopyStudentFeeAssignmentRuleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { statusCode = 400, message = "Validation failed", errors = ModelState });

            if (dto.SourceAcademicYearId == dto.TargetAcademicYearId)
                return BadRequest(new { statusCode = 400, message = "Source and Target Academic Year cannot be the same" });

            var rules = await _repository.GetByAcademicYearAndIdsAsync(dto.SourceAcademicYearId, dto.RuleIds);

            if (rules == null || !rules.Any())
                return NotFound(new { statusCode = 404, message = "No rules found to copy" });
            bool hasTermWise = rules.Any(r => 
            
             r.FeeCategory != null && r.FeeCategory.CategoryType == FeeCategoryType.TermWise);

            if (hasTermWise && !await _termRepository.HasTermsAsync(dto.TargetAcademicYearId))
            {
                return BadRequest(new
                {
                    statusCode = 409,
                    message = "Cannot copy TermWise rules because the target academic year has no terms created."
                });
            }


            var copies = rules.Select(r => StudentFeeAssignmentRuleMapper.ToCopy(r, dto.TargetAcademicYearId)).ToList();

            await _repository.AddRangeAsync(copies);

            return Ok(new
            {
                statusCode = 200,
                message = "Student Fee Assignment Rules copied successfully",
                data = copies.Select(x => new { x.Id, x.FeeAssignmentRuleName })
            });
        }

    }
}

