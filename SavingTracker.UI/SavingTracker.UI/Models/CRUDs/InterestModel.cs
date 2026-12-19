using SavingTracker.UI.Models.Common;

namespace SavingTracker.UI.Models.CRUDs
{
    public class InterestModel
    {
        [CustomColumn(DisplayName = "Id", Order = 0, Visible = false)]
        public int Id { get; set; }

        [CustomColumn(DisplayName = "Savings Plan Id", Order = 1, Visible = false)]
        public int SavingsPlanId { get; set; }

        [CustomColumn(DisplayName = "Date", Order = 2, FormatString = "dd/MM/yyyy")]
        public DateTime? Date { get; set; }

        [CustomColumn(DisplayName = "Amount", Order = 3, FormatString = "N2")]
        public decimal Amount { get; set; }

        [CustomColumn(DisplayName = "Bank", Order = 4)]
        public string? Bank { get; set; }

        [CustomColumn(DisplayName = "Note", Order = 5)]
        public string? Note { get; set; }
    }
}
