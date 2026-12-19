
using Microsoft.EntityFrameworkCore;
using SavingTracker.Data.Context;
using SavingTracker.Data.Models;
using SavingTraker.App.Dtos.CRUDs;
using SavingTraker.App.Exceptions;
using SavingTraker.App.Interfaces;

namespace SavingTraker.App.Services
{
    public class InterestService(IUserInfo userInfo, AppDbContext db) : IInterestService
    {

        public async Task<List<InterestDto>> GetAll(CancellationToken cancellationToken)
        {
            return await db.Interests
                .Select(i => new InterestDto
                {
                    Id = i.Id,
                    SavingsPlanId = i.SavingsPlanId,
                    BankId = i.BankId,
                    BankName = i.Bank != null ? i.Bank.Name : null,
                    Date = i.Date,
                    Amount = i.Amount,
                    Note = i.Note
                }).OrderByDescending(i => i.Date).ToListAsync(cancellationToken);
        }

        public async Task<List<InterestDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            return await db.Interests
                .Where(i => i.SavingsPlanId == savingsPlanId)
                .Select(i => new InterestDto
                {
                    Id = i.Id,
                    SavingsPlanId = i.SavingsPlanId,
                    BankId = i.BankId,
                    BankName = i.Bank != null ? i.Bank.Name : null,
                    Date = i.Date,
                    Amount = i.Amount,
                    Note = i.Note
                }).OrderByDescending(i => i.Date).ToListAsync(cancellationToken);
        }

        public async Task<InterestDto> GetById(int Id, CancellationToken cancellationToken)
        {
            var entity = await db.Interests.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("Interest", Id);
            }

            var bank = entity.BankId.HasValue
                ? await db.Banks.FindAsync(entity.BankId.Value, cancellationToken)
                : null;

            return new InterestDto
            {
                Id = entity.Id,
                SavingsPlanId = entity.SavingsPlanId,
                BankId = entity.BankId,
                BankName = bank?.Name,
                Date = entity.Date,
                Amount = entity.Amount,
                Note = entity.Note
            };
        }

        public async Task<int> UpSert(InterestDto dto, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.Interests.FindAsync(dto.Id, cancellationToken);
            if (entity == null)
            {
                entity = new Interest
                {
                    SavingsPlanId = dto.SavingsPlanId,
                    BankId = dto.BankId,
                    Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
                    Amount = dto.Amount,
                    Note = dto.Note
                };
                db.Interests.Add(entity);
            }
            else
            {
                entity.SavingsPlanId = dto.SavingsPlanId;
                entity.BankId = dto.BankId;
                entity.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
                entity.Amount = dto.Amount;
                entity.Note = dto.Note;
                db.Interests.Update(entity);
            }
            await db.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }

        public async Task<List<int>> BulkUpsert(List<InterestDto> dtos, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            List<int> ids = new List<int>();
            foreach (var item in dtos)
            {
                await UpSert(item, cancellationToken);
                ids.Add(item.Id);
            }

            return ids;
        }

        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.Interests.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("Interest", Id);
            }
            db.Interests.Remove(entity);
            return await db.SaveChangesAsync(cancellationToken);
        }

    }
}
