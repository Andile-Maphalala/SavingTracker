using SavingTracker.UI.Models.Common;

namespace SavingTracker.UI.Models.CRUDs
{
    public class CardExpenseModel
    {
        [CustomColumn(DisplayName = "Id", Order = 0, Visible = false)]
        public int Id { get; set; }

        [CustomColumn(DisplayName = "Savings Plan Id", Order = 1, Visible = false)]
        public int SavingsPlanId { get; set; }

        [CustomColumn(DisplayName = "Withdrawal Id", Order = 2, Visible = false)]
        public int? WithdrawalId { get; set; }

        [CustomColumn(DisplayName = "Category Id", Order = 2, Visible = false)]
        public int ExpenseCategoryId { get; set; }

        [CustomColumn(DisplayName = "Date", Order = 3, FormatString = "d MMMM yyyy")]
        public DateTime? Date { get; set; }

        [CustomColumn(DisplayName = "Description", Order = 4)]
        public string Description { get; set; }

        [CustomColumn(DisplayName = "Category", Order = 5)]
        public string? ExpenseCategoryName { get; set; }

        [CustomColumn(DisplayName = "Amount", Order = 6, FormatString = "N2")]
        public decimal Amount { get; set; }

        [CustomColumn(DisplayName = "Withdrawal Date", Order = 7, FormatString = "d MMMM yyyy")]
        public DateTime? WithdrawalDate { get; set; }

        [CustomColumn(DisplayName = "Withdrawal Amount", Order = 8, FormatString = "N2")]
        public decimal? WithdrawalAmount { get; set; }
    }
}
