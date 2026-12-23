using Microsoft.EntityFrameworkCore;
using SavingTracker.Data.Context;
using SavingTraker.App.Dtos.Summary;
using SavingTraker.App.Exceptions;
using SavingTraker.App.Interfaces;

namespace SavingTraker.App.Services
{
    public class StatsService(AppDbContext db) : IStatsService
    {
        public async Task<List<CashflowPointDto>> GetCashflow(int savingsPlanId, int months, CancellationToken cancellationToken)
        {
            var plan = await db.SavingsPlans.FindAsync(savingsPlanId, cancellationToken)
                ?? throw new NotFoundException("Savings Plan", savingsPlanId);

            DateTime? from = null;
            if (months > 0)
            {
                from = FirstOfMonth(DateTime.UtcNow).AddMonths(-(months - 1));
            }

            // All-time records (no date filter) so the running balance starts at plan inception,
            // even when the requested window is shorter.
            var contributions = await db.Contributions
                .Where(c => c.Member.SavingsPlanId == savingsPlanId)
                .Select(c => new { c.Date, c.Amount })
                .ToListAsync(cancellationToken);
            var interests = await db.Interests
                .Where(i => i.SavingsPlanId == savingsPlanId)
                .Select(i => new { i.Date, i.Amount })
                .ToListAsync(cancellationToken);
            var withdrawals = await db.Withdrawals
                .Where(w => w.SavingsPlanId == savingsPlanId)
                .Select(w => new { w.Date, w.Amount })
                .ToListAsync(cancellationToken);
            var returns = await db.ReturnDeposits
                .Where(r => r.SavingsPlanId == savingsPlanId)
                .Select(r => new { r.Date, r.Amount })
                .ToListAsync(cancellationToken);

            var buckets = new SortedDictionary<DateTime, CashflowPointDto>();

            void Add(DateTime date, decimal amount, bool isMoneyIn)
            {
                var key = FirstOfMonth(date);
                if (!buckets.TryGetValue(key, out var point))
                {
                    point = new CashflowPointDto { Month = key };
                    buckets[key] = point;
                }
                if (isMoneyIn)
                {
                    point.MoneyIn += amount;
                }
                else
                {
                    point.MoneyOut += amount;
                }
            }

            foreach (var c in contributions)
            {
                Add(c.Date, c.Amount, true);
            }
            foreach (var i in interests)
            {
                Add(i.Date, i.Amount, true);
            }
            foreach (var r in returns)
            {
                Add(r.Date, r.Amount, true);
            }
            foreach (var w in withdrawals)
            {
                Add(w.Date, w.Amount, false);
            }

            // Running account balance (contributions + interest + returns - withdrawals) over all months.
            decimal running = 0m;
            foreach (var month in buckets.Keys)
            {
                running += buckets[month].MoneyIn - buckets[month].MoneyOut;
                buckets[month].Balance = running;
            }

            var start = from ?? (buckets.Count > 0 ? buckets.Keys.First() : FirstOfMonth(DateTime.UtcNow));
            var end = FirstOfMonth(DateTime.UtcNow);

            // Emit the window months, carrying the balance forward through gaps so the
            // first window point already includes everything that happened before it.
            var result = new List<CashflowPointDto>();
            var cursor = start;
            decimal carry = 0m;
            foreach (var month in buckets.Keys)
            {
                while (cursor < month)
                {
                    if (cursor >= start && cursor <= end)
                    {
                        result.Add(new CashflowPointDto { Month = cursor, Balance = carry });
                    }
                    cursor = cursor.AddMonths(1);
                }

                carry = buckets[month].Balance;
                if (cursor >= start && cursor <= end)
                {
                    result.Add(buckets[month]);
                }
                cursor = cursor.AddMonths(1);
            }
            while (cursor <= end)
            {
                result.Add(new CashflowPointDto { Month = cursor, Balance = carry });
                cursor = cursor.AddMonths(1);
            }

            return result;
        }

        public async Task<List<CategorySpendDto>> GetSpendByCategory(int savingsPlanId, CancellationToken cancellationToken)
        {
            var plan = await db.SavingsPlans.FindAsync(savingsPlanId, cancellationToken)
                ?? throw new NotFoundException("Savings Plan", savingsPlanId);

            return await db.CardExpenses
                .Where(ce => ce.SavingsPlanId == savingsPlanId)
                .GroupBy(ce => new { ce.ExpenseCategoryId, ce.ExpenseCategory.Name })
                .Select(g => new CategorySpendDto
                {
                    CategoryId = g.Key.ExpenseCategoryId,
                    CategoryName = g.Key.Name,
                    Amount = g.Sum(ce => ce.Amount)
                })
                .OrderByDescending(x => x.Amount)
                .ToListAsync(cancellationToken);
        }

        public async Task<WithdrawalStatsDto> GetWithdrawalStats(int withdrawalId, CancellationToken cancellationToken)
        {
            var withdrawal = await db.Withdrawals.FindAsync(withdrawalId, cancellationToken)
                ?? throw new NotFoundException("Withdrawal", withdrawalId);

            var expenses = await db.CardExpenses
                .Where(ce => ce.WithdrawalId == withdrawalId)
                .Select(ce => new
                {
                    ce.Date,
                    ce.Description,
                    ce.Amount,
                    ce.ExpenseCategoryId,
                    CategoryName = ce.ExpenseCategory.Name
                })
                .OrderByDescending(ce => ce.Amount)
                .ToListAsync(cancellationToken);

            var totalExpenses = expenses.Sum(e => e.Amount);

            var breakdown = expenses
                .GroupBy(e => new { e.ExpenseCategoryId, e.CategoryName })
                .Select(g => new CategorySpendDto
                {
                    CategoryId = g.Key.ExpenseCategoryId,
                    CategoryName = g.Key.CategoryName,
                    Amount = g.Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.Amount)
                .ToList();

            var daily = expenses
                .GroupBy(e => e.Date.Date)
                .Select(g => new DailySpendDto
                {
                    Date = g.Key,
                    Amount = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.Date)
                .ToList();

            var top = expenses
                .Take(5)
                .Select(e => new TopExpenseDto
                {
                    Date = e.Date,
                    Description = e.Description,
                    CategoryName = e.CategoryName,
                    Amount = e.Amount
                })
                .ToList();

            return new WithdrawalStatsDto
            {
                WithdrawalId = withdrawal.Id,
                Date = withdrawal.Date,
                Amount = withdrawal.Amount,
                Note = withdrawal.Note,
                TotalExpenses = totalExpenses,
                Leftover = withdrawal.Amount - totalExpenses,
                ExpenseCount = expenses.Count,
                AverageExpense = expenses.Count > 0 ? Math.Round(totalExpenses / expenses.Count, 2) : 0m,
                CategoryBreakdown = breakdown,
                DailySpend = daily,
                TopExpenses = top
            };
        }

        private static DateTime FirstOfMonth(DateTime date) =>
            DateTime.SpecifyKind(new DateTime(date.Year, date.Month, 1), DateTimeKind.Utc);
    }
}
