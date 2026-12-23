using SavingTracker.UI.Models.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IExpenseCategoryService
    {
       Task<List<ExpenseCategoryModel>> GetAll(int? savingsPlanId, CancellationToken cancellationToken);
       Task<ExpenseCategoryModel?> GetById(int Id, CancellationToken cancellationToken);
       Task<int> UpSert(ExpenseCategoryModel model, CancellationToken cancellationToken);
       Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
