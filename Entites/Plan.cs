using GymManagementSystem.Entites.Enums;

namespace GymManagementSystem.Entites
{
    public class Plan : BaseEntity<int>
    {
       
        public string Name { get; set; }
       
        public string Description { get; set; }
        public int DurationDays {  get; set; }
        public decimal Price {  get; set; }
        public bool IsActive { get; set; }
        //nav property
        public ICollection<Membership> Members {  get; set; }

    }
}
