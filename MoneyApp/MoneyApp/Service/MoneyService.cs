using Microsoft.EntityFrameworkCore;
using MoneyApp.Data;
using MoneyApp.Models;

namespace MoneyApp.Service
{
    public class BudgetService
    {
        private readonly BudgetDbContext _context;

        public BudgetService(BudgetDbContext context)
        {
            _context = context;
        }

        public async Task<List<Transaction>> GetUserTransactionsAsync(int userId)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<Transaction> GetTransactionByIdAsync(int id, int userId)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null || transaction.UserId != userId)
            {
                throw new KeyNotFoundException();
            }
            return transaction;
        }

        public async Task<Transaction> AddTransactionAsync(Transaction transaction, int userId)
        {
            transaction.UserId = userId;

            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.AccountBalance += transaction.Amount;
            }

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public async Task<bool> DeleteTransactionAsync(int id, int userId)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null || transaction.UserId != userId)
            {
                return false;
            }

            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.AccountBalance -= transaction.Amount;
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetUserBalanceAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user?.AccountBalance ?? 0;
        }

        public async Task<List<Transaction>> GetTransactionsByPeriodAsync(int userId, DateTime startDate, DateTime endDate)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId && t.CreatedAt >= startDate && t.CreatedAt <= endDate)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
