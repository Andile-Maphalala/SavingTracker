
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
                    Date = i.Date,
                    Amount = i.Amount,
                    Note = i.Note,
                    Bank = i.Bank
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
                    Date = i.Date,
                    Amount = i.Amount,
                    Note = i.Note,
                    Bank = i.Bank
                }).OrderByDescending(i => i.Date).ToListAsync(cancellationToken);
        }

        public async Task<InterestDto> GetById(int Id, CancellationToken cancellationToken)
        {
            var entity = await db.Interests.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("Interest", Id);
            }

            return new InterestDto
            {
                Id = entity.Id,
                SavingsPlanId = entity.SavingsPlanId,
                Date = entity.Date,
                Amount = entity.Amount,
                Note = entity.Note,
                Bank = entity.Bank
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
                    Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
                    Amount = dto.Amount,
                    Note = dto.Note,
                    Bank = dto.Bank
                };
                db.Interests.Add(entity);
            }
            else
            {
                entity.SavingsPlanId = dto.SavingsPlanId;
                entity.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
                entity.Amount = dto.Amount;
                entity.Note = dto.Note;
                entity.Bank = dto.Bank;
                db.Interests.Update(entity);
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
