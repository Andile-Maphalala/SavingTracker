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

            var contributions = await db.Contributions
                .Where(c => c.Member.SavingsPlanId == savingsPlanId && (from == null || c.Date >= from.Value))
                .Select(c => new { c.Date, c.Amount })
                .ToListAsync(cancellationToken);
            var interests = await db.Interests
                .Where(i => i.SavingsPlanId == savingsPlanId && (from == null || i.Date >= from.Value))
                .Select(i => new { i.Date, i.Amount })
                .ToListAsync(cancellationToken);
            var withdrawals = await db.Withdrawals
                .Where(w => w.SavingsPlanId == savingsPlanId && (from == null || w.Date >= from.Value))
                .Select(w => new { w.Date, w.Amount })
                .ToListAsync(cancellationToken);
            var returns = await db.ReturnDeposits
                .Where(r => r.SavingsPlanId == savingsPlanId && (from == null || r.Date >= from.Value))
                .Select(r => new { r.Date, r.Amount })
                .ToListAsync(cancellationToken);

            var buckets = new Dictionary<DateTime, CashflowPointDto>();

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

            var start = from ?? (buckets.Count > 0 ? buckets.Keys.Min() : FirstOfMonth(DateTime.UtcNow));
            var end = FirstOfMonth(DateTime.UtcNow);

            var result = new List<CashflowPointDto>();
            for (var month = start; month <= end; month = month.AddMonths(1))
            {
                result.Add(buckets.TryGetValue(month, out var existing)
                    ? existing
                    : new CashflowPointDto { Month = month });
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

            var breakdown = await db.CardExpenses
                .Where(ce => ce.WithdrawalId == withdrawalId)
                .GroupBy(ce => new { ce.ExpenseCategoryId, ce.ExpenseCategory.Name })
                .Select(g => new CategorySpendDto
                {
                    CategoryId = g.Key.ExpenseCategoryId,
                    CategoryName = g.Key.Name,
                    Amount = g.Sum(ce => ce.Amount)
                })
                .OrderByDescending(x => x.Amount)
                .ToListAsync(cancellationToken);

            var totalExpenses = breakdown.Sum(b => b.Amount);

            return new WithdrawalStatsDto
            {
                WithdrawalId = withdrawal.Id,
                Date = withdrawal.Date,
                Amount = withdrawal.Amount,
                Note = withdrawal.Note,
                TotalExpenses = totalExpenses,
                Leftover = withdrawal.Amount - totalExpenses,
                CategoryBreakdown = breakdown
            };
        }

        private static DateTime FirstOfMonth(DateTime date) =>
            DateTime.SpecifyKind(new DateTime(date.Year, date.Month, 1), DateTimeKind.Utc);
    }
}
