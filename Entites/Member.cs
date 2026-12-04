using GymManagementSystem.Entites.Enums;

namespace GymManagementSystem.Entites
{//TABLE
    public class Member : GymUser
    {

        //  public DateTime JoinDate {  get; set; } //CreatedAt - - > JoinDate
        public string? Photo {  get; set; }

        //Nav property
        public ICollection<Membership> Plans {  get; set; }





    }
}
