
using Microsoft.EntityFrameworkCore;
using SavingTracker.Data.Context;
using SavingTracker.Data.Models;
using SavingTraker.App.Dtos.CRUDs;
using SavingTraker.App.Exceptions;
using SavingTraker.App.Interfaces;

namespace SavingTraker.App.Services
{
    public class CardExpenseService(IUserInfo userInfo, AppDbContext db) : ICardExpenseService
    {

        public async Task<List<CardExpenseDto>> GetAll(CancellationToken cancellationToken)
        {
            return await db.CardExpenses
                .Select(ce => new CardExpenseDto
                {
                    Id = ce.Id,
                    SavingsPlanId = ce.SavingsPlanId,
                    WithdrawalId = ce.WithdrawalId,
                    ExpenseCategoryId = ce.ExpenseCategoryId,
                    ExpenseCategoryName = ce.ExpenseCategory.Name,
                    Date = ce.Date,
                    Description = ce.Description,
                    Amount = ce.Amount,
                    WithdrawalDate = ce.Withdrawal != null ? ce.Withdrawal.Date : (DateTime?)null,
                    WithdrawalAmount = ce.Withdrawal != null ? ce.Withdrawal.Amount : (decimal?)null
                }).OrderByDescending(ce => ce.Date).ToListAsync(cancellationToken);
        }

        public async Task<List<CardExpenseDto>> GetAllByWithdrawalId(int withdrawalId, CancellationToken cancellationToken)
        {
            return await db.CardExpenses
                .Where(ce => ce.WithdrawalId == withdrawalId)
                .Select(ce => new CardExpenseDto
                {
                    Id = ce.Id,
                    SavingsPlanId = ce.SavingsPlanId,
                    WithdrawalId = ce.WithdrawalId,
                    ExpenseCategoryId = ce.ExpenseCategoryId,
                    ExpenseCategoryName = ce.ExpenseCategory.Name,
                    Date = ce.Date,
                    Description = ce.Description,
                    Amount = ce.Amount,
                    WithdrawalDate = ce.Withdrawal != null ? ce.Withdrawal.Date : (DateTime?)null,
                    WithdrawalAmount = ce.Withdrawal != null ? ce.Withdrawal.Amount : (decimal?)null
                }).OrderByDescending(ce => ce.Date).ToListAsync(cancellationToken);
        }

        public async Task<List<CardExpenseDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            return await db.CardExpenses
                .Where(ce => ce.SavingsPlanId == savingsPlanId)
                .Select(ce => new CardExpenseDto
                {
                    Id = ce.Id,
                    SavingsPlanId = ce.SavingsPlanId,
                    WithdrawalId = ce.WithdrawalId,
                    ExpenseCategoryId = ce.ExpenseCategoryId,
                    ExpenseCategoryName = ce.ExpenseCategory.Name,
                    Date = ce.Date,
                    Description = ce.Description,
                    Amount = ce.Amount,
                    WithdrawalDate = ce.Withdrawal != null ? ce.Withdrawal.Date : (DateTime?)null,
                    WithdrawalAmount = ce.Withdrawal != null ? ce.Withdrawal.Amount : (decimal?)null
                }).OrderByDescending(ce => ce.Date).ToListAsync(cancellationToken);
        }

        public async Task<CardExpenseDto> GetById(int Id, CancellationToken cancellationToken)
        {
            var entity = await db.CardExpenses.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("CardExpense", Id);
            }

            var category = await db.ExpenseCategories.FindAsync(entity.ExpenseCategoryId, cancellationToken);
            var withdrawal = entity.WithdrawalId != null
                ? await db.Withdrawals.FindAsync(entity.WithdrawalId, cancellationToken)
                : null;

            return new CardExpenseDto
            {
                Id = entity.Id,
                SavingsPlanId = entity.SavingsPlanId,
                WithdrawalId = entity.WithdrawalId,
                ExpenseCategoryId = entity.ExpenseCategoryId,
                ExpenseCategoryName = category?.Name,
                Date = entity.Date,
                Description = entity.Description,
                Amount = entity.Amount,
                WithdrawalDate = withdrawal?.Date,
                WithdrawalAmount = withdrawal?.Amount
            };
        }

        public async Task<int> UpSert(CardExpenseDto dto, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.CardExpenses.FindAsync(dto.Id, cancellationToken);
            if (entity == null)
            {
                entity = new CardExpense
                {
                    SavingsPlanId = dto.SavingsPlanId,
                    WithdrawalId = dto.WithdrawalId,
                    ExpenseCategoryId = dto.ExpenseCategoryId,
                    Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
                    Description = dto.Description,
                    Amount = dto.Amount
                };
                db.CardExpenses.Add(entity);
            }
            else
            {
                entity.SavingsPlanId = dto.SavingsPlanId;
                entity.WithdrawalId = dto.WithdrawalId;
                entity.ExpenseCategoryId = dto.ExpenseCategoryId;
                entity.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
                entity.Description = dto.Description;
                entity.Amount = dto.Amount;
                db.CardExpenses.Update(entity);
            }
            await db.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }

        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.CardExpenses.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("CardExpense", Id);
            }
            db.CardExpenses.Remove(entity);
            return await db.SaveChangesAsync(cancellationToken);
        }

    }
}
