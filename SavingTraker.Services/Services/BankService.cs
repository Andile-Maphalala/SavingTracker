
using Microsoft.EntityFrameworkCore;
using SavingTracker.Data.Context;
using SavingTracker.Data.Models;
using SavingTraker.App.Dtos.CRUDs;
using SavingTraker.App.Exceptions;
using SavingTraker.App.Interfaces;

namespace SavingTraker.App.Services
{
    public class BankService(IUserInfo userInfo, AppDbContext db) : IBankService
    {

        public async Task<List<BankDto>> GetAll(CancellationToken cancellationToken)
        {
            return await db.Banks
                .Select(b => new BankDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    TotalInterest = b.Interests.Sum(i => i.Amount)
                }).OrderBy(b => b.Name).ToListAsync(cancellationToken);
        }

        public async Task<BankDto> GetById(int Id, CancellationToken cancellationToken)
        {
            var entity = await db.Banks.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("Bank", Id);
            }

            var totalInterest = await db.Interests
                .Where(i => i.BankId == entity.Id)
                .SumAsync(i => i.Amount, cancellationToken);

            return new BankDto
            {
                Id = entity.Id,
                Name = entity.Name,
                TotalInterest = totalInterest
            };
        }

        public async Task<int> UpSert(BankDto dto, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.Banks.FindAsync(dto.Id, cancellationToken);
            if (entity == null)
            {
                entity = new Bank
                {
                    Name = dto.Name
                };
                db.Banks.Add(entity);
            }
            else
            {
                entity.Name = dto.Name;
                db.Banks.Update(entity);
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
            var entity = await db.Banks.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("Bank", Id);
            }
            db.Banks.Remove(entity);
            return await db.SaveChangesAsync(cancellationToken);
        }

    }
}
