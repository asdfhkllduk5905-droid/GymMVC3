using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entites
{
    public class Membership:BaseEntity<int>
    {
        public int PlanId {  get; set; }//fk
        public Plan Plan {  get; set; }//nav
        public int MemberId { get; set; }//fk
        public Member Member { get; set; }//nav
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming"
                             : EndDate > DateTime.Now ? "Active"
                             : "Expired";
            




    }
}
