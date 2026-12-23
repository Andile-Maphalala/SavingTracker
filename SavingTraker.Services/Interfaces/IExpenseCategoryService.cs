using SavingTraker.App.Dtos.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IExpenseCategoryService
    {
        Task<List<ExpenseCategoryDto>> GetAll(int? savingsPlanId, CancellationToken cancellationToken);
        Task<ExpenseCategoryDto> GetById(int Id, CancellationToken cancellationToken);
        Task<int> UpSert(ExpenseCategoryDto dto, CancellationToken cancellationToken);
        Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
