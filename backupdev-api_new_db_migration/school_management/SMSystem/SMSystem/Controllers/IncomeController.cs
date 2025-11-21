using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.ModelDTO.IncomeDTO;
using SMSystem.Services.Mappers;
using System.Collections.Generic;
using System.Threading.Tasks;
using SMSystem.Repository;
using SMSystem.Services.Repository;
using SMSystem.Entity.DatabaseContext;

namespace SMSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomeController : ControllerBase
    {
        private readonly IncomeInterface _incomeService;
        private readonly FeeTypeInterface _feeTypeRepository;
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _classInterface;
        private readonly DivisionInterface _divisionInterface;
        private readonly StudentInterface _studentInterface;

        public IncomeController(IncomeInterface incomeService, FeeTypeInterface feeTypeRepository, ApplicationDbContext context, ClassInterface classInterface, DivisionInterface divisionInterface, StudentInterface studentInterface)
        {
            _incomeService = incomeService;
            _feeTypeRepository = feeTypeRepository;
            _context = context;
            _classInterface = classInterface;
            _divisionInterface = divisionInterface;
            _studentInterface = studentInterface;


        }

        // Controller method to get all incomes
        [HttpGet("get-Income-all")]
        public async Task<IActionResult> GetAllIncomes()
        {
            var incomes = await _incomeService.GetAllAsync();
            var incomeDtos = incomes.ConvertAll(i => i.ToGetIncomeDTO());
            return Ok(incomeDtos);
        }

        // Controller method to get income by ID
        [HttpGet("get-Income-by-id/{id}")]
        public async Task<IActionResult> GetIncome([FromRoute] int id)
        {
            var income = await _incomeService.GetIncomeByIdAsync(id);
            if (income == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var incomeDtos = income.ToGetIncomeDTO();
            return Ok(incomeDtos);
        }
        // POST: api/Income
        [HttpPost("add-Income")]
        public async Task<IActionResult> CreateIncome(CreateIncomeDTO incomeDto)
        {
            var income = incomeDto.ToCreateIncomeDTO();

            var createdIncome = await _incomeService.CreateIncomeAsync(income);

            createdIncome.Class = await _classInterface.GetClassByIdAsync(createdIncome.ClassId);
            createdIncome.Division = await _divisionInterface.GetDivisionByIdAsync(createdIncome.DivisionId);
            createdIncome.FeeType = await _feeTypeRepository.GetFeeTypeByIdAsync(createdIncome.FeeTypeId);
            createdIncome.Student = await _studentInterface.GetStudentByIdAsync(createdIncome.StudentId);

            var createdIncomeDTO = createdIncome.ToGetIncomeDTO();

            return CreatedAtAction(nameof(GetIncome), new { id = createdIncomeDTO.IncomeId }, createdIncomeDTO);
        }

        // PUT: api/Income/{id}
        [HttpPut("update-Income/{id}")]
        public async Task<IActionResult> UpdateIncome(int id, CreateIncomeDTO updateIncomeDto)
        {
            var income = updateIncomeDto.ToCreateIncomeDTO();
            var updatedIncome = await _incomeService.UpdateIncomeAsync(id, income);

            if (updatedIncome == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(updatedIncome.ToGetIncomeDTO());
        }

        // DELETE: api/Income/{id}
        [HttpDelete("delete-Income/{id}")]
        public async Task<IActionResult> DeleteIncome(int id)
        {
            var deletedIncome = await _incomeService.DeleteIncomeAsync(id);

            if (deletedIncome == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(new { message = "Data deleted" });
        }

        [HttpGet("get-Income-by-id-and-AcademicYear/{IncomeId:int}/{academicYearId:int}")]
        public async Task<IActionResult> GetIncomeByIdAndAcademicYear(int IncomeId, int academicYearId)
        {
            {
                try
                {
                    var Income = await _incomeService.GetIncomeByIdAndAcademicYearAsync(IncomeId, academicYearId);
                    if (Income == null)
                    {
                        return NotFound(new { message = "No data found" });
                    }

                    var IncomeDTO = Income.ToGetIncomeDTO();
                    return Ok(IncomeDTO);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = ex.Message });
                }
            }
        }
    }
}
