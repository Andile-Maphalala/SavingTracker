using SavingTracker.UI.Models.Summary;

namespace SavingTraker.App.Interfaces
{
    public interface IStatsService
    {
        Task<List<CashflowPointModel>> GetCashflow(int savingsPlanId, int months, CancellationToken cancellationToken);
        Task<List<CategorySpendModel>> GetSpendByCategory(int savingsPlanId, CancellationToken cancellationToken);
        Task<WithdrawalStatsModel> GetWithdrawalStats(int withdrawalId, CancellationToken cancellationToken);
    }
}
