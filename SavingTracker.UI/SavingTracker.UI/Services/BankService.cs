
using MapsterMapper;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.CRUDs;
using SavingTraker.App.Interfaces;

namespace SavingTracker.UI.Services
{
    public class BankService(SavingTrackerApiClient apiClient, IMapper mapper) : IBankService
    {
        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiBankDeleteAsync(Id, cancellationToken);
            return result;
        }

        public async Task<List<BankModel>> GetAll(CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiBankGetAllAsync(cancellationToken);
            var mappedResult = mapper.Map<List<BankModel>>(result);
            return mappedResult;
        }

        public async Task<BankModel?> GetById(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiBankGetByIdAsync(Id, cancellationToken);
            var mappedResult = mapper.Map<BankModel>(result);
            return mappedResult;
        }

        public async Task<int> UpSert(BankModel model, CancellationToken cancellationToken)
        {
            var dto = mapper.Map<BankDto>(model);
            var result = await apiClient.ApiBankUpSertAsync(dto, cancellationToken);
            return result;
        }
    }
}
