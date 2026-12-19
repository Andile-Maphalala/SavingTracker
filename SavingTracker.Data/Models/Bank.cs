
namespace SavingTracker.Data.Models
{
    public class Bank
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Interest> Interests { get; set; }
    }
}
