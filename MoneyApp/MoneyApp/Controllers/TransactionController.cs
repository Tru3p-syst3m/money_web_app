using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MoneyApp.Models;
using MoneyApp.Service;

namespace MoneyApp.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    [Authorize]
    public class TransactionController : ControllerBase
    {
        private readonly BudgetService _budgetService;

        public TransactionController(BudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Transaction>>> GetTransactions()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var transactions = await _budgetService.GetUserTransactionsAsync(userId);
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            try
            {
                var transaction = await _budgetService.GetTransactionByIdAsync(id, userId);
                return Ok(transaction);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult<Transaction>> AddTransaction([FromBody] TransactionCreateModel model)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var transaction = new Transaction
            {
                Amount = model.Amount,
                Description = model.Description ?? string.Empty
            };

            var createdTransaction = await _budgetService.AddTransactionAsync(transaction, userId);
            return CreatedAtAction(nameof(GetTransaction), new { id = createdTransaction.Id }, createdTransaction);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTransaction(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var result = await _budgetService.DeleteTransactionAsync(id, userId);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("period")]
        public async Task<ActionResult<List<Transaction>>> GetTransactionsByPeriod([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var transactions = await _budgetService.GetTransactionsByPeriodAsync(userId, startDate, endDate);
            return Ok(transactions);
        }
    }

    public class TransactionCreateModel
    {
        public int Amount { get; set; }
        public string? Description { get; set; }
    }
}