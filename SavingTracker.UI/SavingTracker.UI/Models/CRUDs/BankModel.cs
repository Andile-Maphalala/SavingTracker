
using SavingTracker.UI.Models.Common;

namespace SavingTracker.UI.Models.CRUDs
{
    public class BankModel
    {
        [CustomColumn(DisplayName = "Id", Order = 0, Visible = false)]
        public int Id { get; set; }

        [CustomColumn(DisplayName = "Name", Order = 1)]
        public string Name { get; set; }

        [CustomColumn(DisplayName = "Total Interest", Order = 2, FormatString = "N2")]
        public decimal TotalInterest { get; set; }
    }
}
