using SavingTracker.UI.Models.Common;

namespace SavingTracker.UI.Models.CRUDs
{
    public class WithdrawalModel
    {
        [CustomColumn(DisplayName = "Id", Order = 0, Visible = false)]
        public int Id { get; set; }

        [CustomColumn(DisplayName = "Savings Plan Id", Order = 1, Visible = false)]
        public int SavingsPlanId { get; set; }

        [CustomColumn(DisplayName = "Date", Order = 2, FormatString = "d MMMM yyyy")]
        public DateTime? Date { get; set; }

        [CustomColumn(DisplayName = "Amount", Order = 3, FormatString = "N2")]
        public decimal Amount { get; set; }

        [CustomColumn(DisplayName = "Total Expenses", Order = 4, FormatString = "N2")]
        public decimal TotalExpenses { get; set; }

        [CustomColumn(DisplayName = "Leftover", Order = 5, FormatString = "N2")]
        public decimal Leftover { get; set; }

        [CustomColumn(DisplayName = "Note", Order = 6)]
        public string? Note { get; set; }
    }
}
