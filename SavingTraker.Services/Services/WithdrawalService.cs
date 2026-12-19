
using Microsoft.EntityFrameworkCore;
using SavingTracker.Data.Context;
using SavingTracker.Data.Models;
using SavingTraker.App.Dtos.CRUDs;
using SavingTraker.App.Exceptions;
using SavingTraker.App.Interfaces;

namespace SavingTraker.App.Services
{
    public class WithdrawalService(IUserInfo userInfo, AppDbContext db) : IWithdrawalService
    {

        public async Task<List<WithdrawalDto>> GetAll(CancellationToken cancellationToken)
        {
            return await db.Withdrawals
                .Select(w => new WithdrawalDto
                {
                    Id = w.Id,
                    SavingsPlanId = w.SavingsPlanId,
                    Date = w.Date,
                    Amount = w.Amount,
                    Note = w.Note,
                    TotalExpenses = w.CardExpenses.Sum(ce => ce.Amount),
                    Leftover = w.Amount - w.CardExpenses.Sum(ce => ce.Amount)
                }).OrderByDescending(w => w.Date).ToListAsync(cancellationToken);
        }

        public async Task<List<WithdrawalDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            return await db.Withdrawals
                .Where(w => w.SavingsPlanId == savingsPlanId)
                .Select(w => new WithdrawalDto
                {
                    Id = w.Id,
                    SavingsPlanId = w.SavingsPlanId,
                    Date = w.Date,
                    Amount = w.Amount,
                    Note = w.Note,
                    TotalExpenses = w.CardExpenses.Sum(ce => ce.Amount),
                    Leftover = w.Amount - w.CardExpenses.Sum(ce => ce.Amount)
                }).OrderByDescending(w => w.Date).ToListAsync(cancellationToken);
        }

        public async Task<WithdrawalDto> GetById(int Id, CancellationToken cancellationToken)
        {
            var entity = await db.Withdrawals.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("Withdrawal", Id);
            }

            var totalExpenses = await db.CardExpenses
                .Where(ce => ce.WithdrawalId == entity.Id)
                .SumAsync(ce => ce.Amount, cancellationToken);

            return new WithdrawalDto
            {
                Id = entity.Id,
                SavingsPlanId = entity.SavingsPlanId,
                Date = entity.Date,
                Amount = entity.Amount,
                Note = entity.Note,
                TotalExpenses = totalExpenses,
                Leftover = entity.Amount - totalExpenses
            };
        }

        public async Task<int> UpSert(WithdrawalDto dto, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.Withdrawals.FindAsync(dto.Id, cancellationToken);
            if (entity == null)
            {
                entity = new Withdrawal
                {
                    SavingsPlanId = dto.SavingsPlanId,
                    Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
                    Amount = dto.Amount,
                    Note = dto.Note
                };
                db.Withdrawals.Add(entity);
            }
            else
            {
                entity.SavingsPlanId = dto.SavingsPlanId;
                entity.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
                entity.Amount = dto.Amount;
                entity.Note = dto.Note;
                db.Withdrawals.Update(entity);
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
            var entity = await db.Withdrawals.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("Withdrawal", Id);
            }
            db.Withdrawals.Remove(entity);
            return await db.SaveChangesAsync(cancellationToken);
        }

    }
}
