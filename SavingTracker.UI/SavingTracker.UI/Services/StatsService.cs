using MapsterMapper;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.Summary;
using SavingTraker.App.Interfaces;

namespace SavingTracker.UI.Services
{
    public class StatsService(SavingTrackerApiClient apiClient, IMapper mapper) : IStatsService
    {
        public async Task<List<CashflowPointModel>> GetCashflow(int savingsPlanId, int months, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiStatsGetCashflowAsync(savingsPlanId, months, cancellationToken);
            var mappedResult = mapper.Map<List<CashflowPointModel>>(result);
            return mappedResult;
        }

        public async Task<List<CategorySpendModel>> GetSpendByCategory(int savingsPlanId, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiStatsGetSpendByCategoryAsync(savingsPlanId, cancellationToken);
            var mappedResult = mapper.Map<List<CategorySpendModel>>(result);
            return mappedResult;
        }

        public async Task<WithdrawalStatsModel> GetWithdrawalStats(int withdrawalId, CancellationToken cancellationToken)
        {
            var result = await apiClient.ApiStatsGetWithdrawalStatsAsync(withdrawalId, cancellationToken);
            var mappedResult = mapper.Map<WithdrawalStatsModel>(result);
            return mappedResult;
        }
    }
}
