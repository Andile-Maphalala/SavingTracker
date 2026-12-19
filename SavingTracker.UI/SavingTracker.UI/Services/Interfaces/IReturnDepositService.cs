using SavingTracker.UI.Models.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IReturnDepositService
    {
       Task<List<ReturnDepositModel>> GetAll(CancellationToken cancellationToken);
       Task<List<ReturnDepositModel>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken);
       Task<ReturnDepositModel?> GetById(int Id, CancellationToken cancellationToken);
       Task<int> UpSert(ReturnDepositModel model, CancellationToken cancellationToken);
       Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
