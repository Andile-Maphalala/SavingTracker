using SavingTraker.App.Dtos.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IInterestService
    {
        Task<List<InterestDto>> GetAll(CancellationToken cancellationToken);
        Task<List<InterestDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken);
        Task<InterestDto> GetById(int Id, CancellationToken cancellationToken);
        Task<int> UpSert(InterestDto dto, CancellationToken cancellationToken);
        Task<List<int>> BulkUpsert(List<InterestDto> dtos, CancellationToken cancellationToken);
        Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
