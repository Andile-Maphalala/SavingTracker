using MapsterMapper;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.CRUDs;
using SavingTraker.App.Interfaces;

namespace SavingTracker.UI.Services
{
    public class WithdrawalService(SavingTrackerApiClient apiClient, IMapper mapper) : IWithdrawalService
    {
        public async Task<int> Delete(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiWithdrawalDeleteAsync(Id, cancellationToken);
            return result;
        }

        public async Task<List<WithdrawalModel>> GetAll(CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiWithdrawalGetAllAsync(cancellationToken);
            var mappedResult = mapper.Map<List<WithdrawalModel>>(result);
            return mappedResult;
        }

        public async Task<List<WithdrawalModel>> GetAllBySavingsPlanId(int savingsPlanId, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiWithdrawalGetAllBySavingsPlanIdAsync(savingsPlanId, cancellationToken);
            var mappedResult = mapper.Map<List<WithdrawalModel>>(result);
            return mappedResult;
        }

        public async Task<WithdrawalModel?> GetById(int Id, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiWithdrawalGetByIdAsync(Id, cancellationToken);
            var mappedResult = mapper.Map<WithdrawalModel>(result);
            return mappedResult;
        }

        public async Task<int> UpSert(WithdrawalModel model, CancellationToken cancellationToken)
        {
            var dto = mapper.Map<WithdrawalDto>(model);
            var result = await apiClient.ApiWithdrawalUpSertAsync(dto, cancellationToken);
            return result;
        }
    }
}
