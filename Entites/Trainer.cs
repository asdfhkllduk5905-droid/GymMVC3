using GymManagementSystem.Entites.Enums;

namespace GymManagementSystem.Entites
{
    public class Trainer : GymUser
    {


        // public DateTime HireDate {  get; set; } //CreatedAt - - > HireDate
        public Speciality Speciality {  get; set; }

        //navigation property:
        public ICollection<Session>Sessions { get; set; }

    }
}
