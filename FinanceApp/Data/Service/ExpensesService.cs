using FinanceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Data.Service
{
    public class ExpensesService : IExpensesService
    {
        private readonly FinanceAppContext _appContext;
        public ExpensesService(FinanceAppContext context) 
        {
            _appContext = context;
        }
        public async Task Add(Expense expense)
        {
            _appContext.Expenses.Add(expense);
            await _appContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Expense>> GetAll()
        {
            var expenses = await _appContext.Expenses.ToListAsync();
            return expenses;
        }

        public IQueryable GetChartData()
        {
            var data = _appContext.Expenses
                                 .GroupBy(e => e.Category)
                                 .Select(g => new
                                 {
                                     Category = g.Key,
                                     Total = g.Sum(e => e.Amount)
                                 });
            return data;
        }
    }
}
