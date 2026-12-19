using SavingTracker.UI.Models.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface ICardExpenseService
    {
       Task<List<CardExpenseModel>> GetAll(CancellationToken cancellationToken);
       Task<List<CardExpenseModel>> GetAllByWithdrawalId(int withdrawalId, CancellationToken cancellationToken);
       Task<CardExpenseModel?> GetById(int Id, CancellationToken cancellationToken);
       Task<int> UpSert(CardExpenseModel model, CancellationToken cancellationToken);
       Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
