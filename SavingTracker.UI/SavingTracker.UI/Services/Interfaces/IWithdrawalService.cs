using SavingTracker.UI.Models.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IWithdrawalService
    {
       Task<List<WithdrawalModel>> GetAll(CancellationToken cancellationToken);
       Task<List<WithdrawalModel>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken);
       Task<WithdrawalModel?> GetById(int Id, CancellationToken cancellationToken);
       Task<int> UpSert(WithdrawalModel model, CancellationToken cancellationToken);
       Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
