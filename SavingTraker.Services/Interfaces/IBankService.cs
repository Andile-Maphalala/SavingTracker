
using SavingTraker.App.Dtos.CRUDs;

namespace SavingTraker.App.Interfaces
{
    public interface IBankService
    {
        Task<List<BankDto>> GetAll(CancellationToken cancellationToken);
        Task<BankDto> GetById(int Id, CancellationToken cancellationToken);
        Task<int> UpSert(BankDto dto, CancellationToken cancellationToken);
        Task<int> Delete(int Id, CancellationToken cancellationToken);
    }
}
