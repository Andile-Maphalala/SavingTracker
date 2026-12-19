using SavingTraker.App.Dtos.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IReturnDepositService
    {
        Task<List<ReturnDepositDto>> GetAll(CancellationToken cancellationToken);
        Task<List<ReturnDepositDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken);
        Task<ReturnDepositDto> GetById(int Id, CancellationToken cancellationToken);
        Task<int> UpSert(ReturnDepositDto dto, CancellationToken cancellationToken);
        Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
