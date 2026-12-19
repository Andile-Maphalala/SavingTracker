
using SavingTracker.UI.Models.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IBankService
    {
       Task<List<BankModel>> GetAll(CancellationToken cancellationToken);
       Task<BankModel?> GetById(int Id, CancellationToken cancellationToken);
       Task<int> UpSert(BankModel model, CancellationToken cancellationToken);
       Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
