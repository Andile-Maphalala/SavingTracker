using SavingTraker.App.Dtos.Summary;

namespace SavingTraker.App.Interfaces
{
    public interface IStatsService
    {
        Task<List<CashflowPointDto>> GetCashflow(int savingsPlanId, int months, CancellationToken cancellationToken);
        Task<List<CategorySpendDto>> GetSpendByCategory(int savingsPlanId, CancellationToken cancellationToken);
        Task<WithdrawalStatsDto> GetWithdrawalStats(int withdrawalId, CancellationToken cancellationToken);
    }
}
