
using Microsoft.EntityFrameworkCore;
using SavingTracker.Data.Context;
using SavingTracker.Data.Models;
using SavingTraker.App.Dtos.CRUDs;
using SavingTraker.App.Exceptions;
using SavingTraker.App.Interfaces;

namespace SavingTraker.App.Services
{
    public class ExpenseCategoryService(IUserInfo userInfo, AppDbContext db) : IExpenseCategoryService
    {

        public async Task<List<ExpenseCategoryDto>> GetAll(int? savingsPlanId, CancellationToken cancellationToken)
        {
            return await db.ExpenseCategories
                .Select(ec => new ExpenseCategoryDto
                {
                    Id = ec.Id,
                    Name = ec.Name,
                    TotalSpent = ec.CardExpenses
                        .Where(ce => savingsPlanId == null || ce.SavingsPlanId == savingsPlanId.Value)
                        .Sum(ce => ce.Amount)
                }).OrderBy(ec => ec.Name).ToListAsync(cancellationToken);
        }

        public async Task<ExpenseCategoryDto> GetById(int Id, CancellationToken cancellationToken)
        {
            var entity = await db.ExpenseCategories.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("ExpenseCategory", Id);
            }

            return new ExpenseCategoryDto
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public async Task<int> UpSert(ExpenseCategoryDto dto, CancellationToken cancellationToken)
        {
            if (!userInfo.IsAdmin())
            {
                throw new Exception("Access denied. Tried to perform unauthorized action.");
            }
            var entity = await db.ExpenseCategories.FindAsync(dto.Id, cancellationToken);
            if (entity == null)
            {
                entity = new ExpenseCategory
                {
                    Name = dto.Name
                };
                db.ExpenseCategories.Add(entity);
            }
            else
            {
                entity.Name = dto.Name;
                db.ExpenseCategories.Update(entity);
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
            var entity = await db.ExpenseCategories.FindAsync(Id, cancellationToken);
            if (entity == null)
            {
                throw new NotFoundException("ExpenseCategory", Id);
            }
            db.ExpenseCategories.Remove(entity);
            return await db.SaveChangesAsync(cancellationToken);
        }

    }
}
