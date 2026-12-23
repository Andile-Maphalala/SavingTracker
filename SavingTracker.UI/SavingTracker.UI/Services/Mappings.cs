using Mapster;
using SavingTracker.ApiClient;
using SavingTracker.UI.Models.CRUDs;
using SavingTracker.UI.Models.Lookups;
using SavingTracker.UI.Models.Summary;

namespace SavingTracker.UI.Services
{
    public class Mappings : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ContributionModel, ContributionDto>()
                .TwoWays();
            config.NewConfig<ContributionTypeModel, ContributionTypeDto>()
                .TwoWays();
            config.NewConfig<MemberModel, MemberDto>()
                .TwoWays();
            config.NewConfig<SavingsPlanModel, SavingsPlanDto>()
                .TwoWays();
            config.NewConfig<ContributionSummaryModel, ContributionSummaryDto>()
                .TwoWays();
            config.NewConfig<DashboardSummaryModel, DashboardSummaryDto>()
                .TwoWays();
            config.NewConfig<MemberDashboardSummaryModel, MemberDashboardSummaryDto>()
                .TwoWays();
            config.NewConfig<LookUpModel, LookUpDto>()
                .TwoWays();
            config.NewConfig<ExpenseCategoryModel, ExpenseCategoryDto>()
                .TwoWays();
            config.NewConfig<InterestModel, InterestDto>()
                .TwoWays();
            config.NewConfig<WithdrawalModel, WithdrawalDto>()
                .TwoWays();
            config.NewConfig<CardExpenseModel, CardExpenseDto>()
                .TwoWays();
            config.NewConfig<ReturnDepositModel, ReturnDepositDto>()
                .TwoWays();
            config.NewConfig<BankModel, BankDto>()
                .TwoWays();
            config.NewConfig<CashflowPointModel, CashflowPointDto>()
                .TwoWays();
            config.NewConfig<CategorySpendModel, CategorySpendDto>()
                .TwoWays();
            config.NewConfig<WithdrawalStatsModel, WithdrawalStatsDto>()
                .TwoWays();
            config.NewConfig<DailySpendModel, DailySpendDto>()
                .TwoWays();
            config.NewConfig<TopExpenseModel, TopExpenseDto>()
                .TwoWays();
        }
    }
}
