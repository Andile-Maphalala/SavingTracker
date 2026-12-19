using SavingTracker.UI.Models.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IInterestService
    {
       Task<List<InterestModel>> GetAll(CancellationToken cancellationToken);
       Task<List<InterestModel>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken);
       Task<InterestModel?> GetById(int Id, CancellationToken cancellationToken);
       Task<int> UpSert(InterestModel model, CancellationToken cancellationToken);
       Task<List<int>> BulkUpsert(List<InterestModel> models, CancellationToken cancellationToken);
       Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
