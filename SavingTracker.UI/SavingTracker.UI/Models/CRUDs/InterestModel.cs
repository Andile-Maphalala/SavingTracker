using SavingTracker.UI.Models.Common;

namespace SavingTracker.UI.Models.CRUDs
{
    public class InterestModel
    {
        [CustomColumn(DisplayName = "Id", Order = 0, Visible = false)]
        public int Id { get; set; }

        [CustomColumn(DisplayName = "Savings Plan Id", Order = 1, Visible = false)]
        public int SavingsPlanId { get; set; }

        [CustomColumn(DisplayName = "Bank Id", Order = 2, Visible = false)]
        public int? BankId { get; set; }

        [CustomColumn(DisplayName = "Date", Order = 3, FormatString = "d MMMM yyyy")]
        public DateTime? Date { get; set; }

        [CustomColumn(DisplayName = "Amount", Order = 4, FormatString = "N2")]
        public decimal Amount { get; set; }

        [CustomColumn(DisplayName = "Bank", Order = 5)]
        public string? BankName { get; set; }

        [CustomColumn(DisplayName = "Note", Order = 6)]
        public string? Note { get; set; }
    }
}
