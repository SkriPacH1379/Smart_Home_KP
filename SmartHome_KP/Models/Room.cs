namespace SmartHome_KP.Models
{
    public class Room
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int UserID { get; set; }

        public virtual User User { get; set; }
    }
}