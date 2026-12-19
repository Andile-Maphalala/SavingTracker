namespace SavingTracker.UI.Models.Summary
{
    public class DashboardSummaryModel
    {
        public int TotalMembers { get; set; }
        public decimal TotalContribution { get; set; }
        public decimal TotalOutstandingAmount { get; set; }
        public decimal PeriodIncome { get; set; }
        public int TotalPeriods { get; set; }
        public decimal TotalInterest { get; set; }
        public decimal TotalWithdrawn { get; set; }
        public decimal TotalCardExpenses { get; set; }
        public decimal TotalReturned { get; set; }
        public decimal ExpectedReturn { get; set; }
        public decimal OutstandingReturn { get; set; }
        public decimal AccountBalance { get; set; }

        public List<MemberDashboardSummaryModel> MemberSummaries { get; set; }
    }
}
