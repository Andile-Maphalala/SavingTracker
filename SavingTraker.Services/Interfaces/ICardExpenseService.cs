using SavingTraker.App.Dtos.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface ICardExpenseService
    {
        Task<List<CardExpenseDto>> GetAll(CancellationToken cancellationToken);
        Task<List<CardExpenseDto>> GetAllByWithdrawalId(int withdrawalId, CancellationToken cancellationToken);
        Task<List<CardExpenseDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken);
        Task<CardExpenseDto> GetById(int Id, CancellationToken cancellationToken);
        Task<int> UpSert(CardExpenseDto dto, CancellationToken cancellationToken);
        Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
