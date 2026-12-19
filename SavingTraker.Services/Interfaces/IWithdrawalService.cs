using SavingTraker.App.Dtos.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IWithdrawalService
    {
        Task<List<WithdrawalDto>> GetAll(CancellationToken cancellationToken);
        Task<List<WithdrawalDto>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken);
        Task<WithdrawalDto> GetById(int Id, CancellationToken cancellationToken);
        Task<int> UpSert(WithdrawalDto dto, CancellationToken cancellationToken);
        Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
