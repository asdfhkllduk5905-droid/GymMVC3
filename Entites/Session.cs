using GymManagementSystem.Entites.Enums;

namespace GymManagementSystem.Entites
{
    public class Session: BaseEntity<int>
    {
      
        public string Description { get; set; }
        public int Capacity {  get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //fk in many;
        public int TrainerId {  get; set; }
        //navigation property:
        public Trainer Trainer { get; set; }


    }
}
