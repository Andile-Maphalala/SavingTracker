using MapsterMapper;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.CRUDs;
using SavingTraker.App.Interfaces;

namespace SavingTracker.UI.Services
{
    public class ReturnDepositService(SavingTrackerApiClient apiClient, IMapper mapper) : IReturnDepositService
    {
        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiReturnDepositDeleteAsync(Id, cancellationToken);
            return result;
        }

        public async Task<List<ReturnDepositModel>> GetAll(CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiReturnDepositGetAllAsync(cancellationToken);
            var mappedResult = mapper.Map<List<ReturnDepositModel>>(result);
            return mappedResult;
        }

        public async Task<List<ReturnDepositModel>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiReturnDepositGetAllBySavingsPlanIdAsync(savingsPlanId, cancellationToken);
            var mappedResult = mapper.Map<List<ReturnDepositModel>>(result);
            return mappedResult;
        }

        public async Task<ReturnDepositModel?> GetById(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiReturnDepositGetByIdAsync(Id, cancellationToken);
            var mappedResult = mapper.Map<ReturnDepositModel>(result);
            return mappedResult;
        }

        public async Task<int> UpSert(ReturnDepositModel model, CancellationToken cancellationToken)
        {
            var dto = mapper.Map<ReturnDepositDto>(model);
            var result = await apiClient.ApiReturnDepositUpSertAsync(dto, cancellationToken);
            return result;
        }
    }
}
