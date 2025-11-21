using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using SMSystem.Services.Mappers;
using System.Collections.Generic;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.ExpensesDTO;
using SMSystem.Entity.ModelDTO.PaymentTypeDTO;
using SMSystem.Services.Repository;

namespace SMSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly ExpensesInterface _expensesService;

        public ExpensesController(ExpensesInterface expensesService)
        {
            _expensesService = expensesService;
        }

        // GET: api/Expenses
        [HttpGet("get-expenses-all/{schoolId:int}")]
        public async Task<IActionResult> GetAllExpenses([FromRoute] int schoolId)
        {
            var expenses = await _expensesService.GetAllAsync(schoolId);
            var expensesTypeDTO = expenses.Select(c => c.ToGetExpensesDTO());

            return Ok(expensesTypeDTO);
        }

        // GET: api/Expenses/5
        [HttpGet("get-expenses-by-id/{id}")]
        public async Task<IActionResult> GetExpenses(int id)
        {
            var expenses = await _expensesService.GetExpensesByIdAsync(id);

            if (expenses == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(expenses.ToGetExpensesDTO());
        }

        // POST: api/Expenses
        [HttpPost("add-expenses")]
        public async Task<IActionResult> PostExpenses(CreateExpensesDTO createExpensesDTO)
        {
            try
            {
                // Trim input values before mapping to entity
                createExpensesDTO.SupplierName = createExpensesDTO.SupplierName?.Trim();
                createExpensesDTO.Status = createExpensesDTO.Status?.Trim();
                createExpensesDTO.Description = createExpensesDTO.Description?.Trim();

                var expenses = createExpensesDTO.ToCreateExpensesDTO();
                var createdExpenses = await _expensesService.CreateExpensesAsync(expenses);

                return CreatedAtAction(nameof(GetExpenses), new { id = createdExpenses.ExpensesId }, createdExpenses.ToGetExpensesDTO());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }


        // PUT: api/Expenses/5
        [HttpPut("update-expenses/{id}")]
        public async Task<IActionResult> PutExpenses(int id, CreateExpensesDTO updateExpensesDTO)
        {
            var expensesToUpdate = updateExpensesDTO.ToCreateExpensesDTO();
            expensesToUpdate.SupplierName?.Trim();
            expensesToUpdate.Status?.Trim();
            expensesToUpdate.Description?.Trim();
            
            var updatedExpenses = await _expensesService.UpdateExpensesAsync(id, expensesToUpdate);

            if (updatedExpenses == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(updatedExpenses.ToGetExpensesDTO());
        }

        // DELETE: api/Expenses/5
        [HttpDelete("delete-expenses/{id}")]
        public async Task<IActionResult> DeleteExpenses(int id)
        {
            var deletedExpenses = await _expensesService.DeleteExpensesAsync(id);

            if (deletedExpenses == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(new { message = "Data deleted" });
        }

        [HttpGet("get-Expenses-by-id-and-AcademicYear/{ExpensesId:int}/{academicYearId:int}")]
        public async Task<IActionResult> GetExpensesByIdAndAcademicYear(int ExpensesId, int academicYearId)
        {
            {
                try
                {
                    var Expenses = await _expensesService.GetExpensesByIdAndAcademicYearAsync(ExpensesId, academicYearId);
                    if (Expenses == null)
                    {
                        return NotFound(new { message = "No data found" });
                    }

                    var ExpensesDTO = Expenses.ToGetExpensesDTO();
                    return Ok(ExpensesDTO);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = ex.Message });
                }
            }
        }
    }
}
