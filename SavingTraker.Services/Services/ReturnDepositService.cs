
using Microsoft.EntityFrameworkCore;
using SavingTracker.Data.Context;
using SavingTracker.Data.Models;
using SavingTraker.App.Dtos.CRUDs;
using SavingTraker.App.Exceptions;
using SavingTraker.App.Interfaces;

namespace SavingTraker.App.Services
{
    public class ReturnDepositService(IUserInfo userInfo, AppDbContext db) : IReturnDepositService
    {

        public async Task<List<ReturnDepositDto>> GetAll(CancellationToken cancellationToken)
        {
            return await db.ReturnDeposits
                .Select(r => new ReturnDepositDto
                {
                    Id = r.Id,
                    SavingsPlanId = r.SavingsPlanId,
                    Date = r.Date,
                    Amount = r.Amount,
                    Note = r.Note
                }).OrderByDescending(r => r.Date).ToListAsync(cancellationToken);
        }

        public async Task<List<ReturnDepositDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            return await db.ReturnDeposits
                .Where(r => r.SavingsPlanId == savingsPlanId)
                .Select(r => new ReturnDepositDto
                {
                    Id = r.Id,
                    SavingsPlanId = r.SavingsPlanId,
                    Date = r.Date,
                    Amount = r.Amount,
                    Note = r.Note
                }).OrderByDescending(r => r.Date).ToListAsync(cancellationToken);
        }

        public async Task<ReturnDepositDto> GetById(int Id, CancellationToken cancellationToken)
        {
            var entity = await db.ReturnDeposits.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("ReturnDeposit", Id);
            }

            return new ReturnDepositDto
            {
                Id = entity.Id,
                SavingsPlanId = entity.SavingsPlanId,
                Date = entity.Date,
                Amount = entity.Amount,
                Note = entity.Note
            };
        }

        public async Task<int> UpSert(ReturnDepositDto dto, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.ReturnDeposits.FindAsync(dto.Id, cancellationToken);
            if (entity == null)
            {
                entity = new ReturnDeposit
                {
                    SavingsPlanId = dto.SavingsPlanId,
                    Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
                    Amount = dto.Amount,
                    Note = dto.Note
                };
                db.ReturnDeposits.Add(entity);
            }
            else
            {
                entity.SavingsPlanId = dto.SavingsPlanId;
                entity.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
                entity.Amount = dto.Amount;
                entity.Note = dto.Note;
                db.ReturnDeposits.Update(entity);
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
            var entity = await db.ReturnDeposits.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("ReturnDeposit", Id);
            }
            db.ReturnDeposits.Remove(entity);
            return await db.SaveChangesAsync(cancellationToken);
        }

    }
}
