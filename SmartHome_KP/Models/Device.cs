using System;

namespace SmartHome_KP.Models
{
    public class Device
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int TypeID { get; set; }
        public int RoomID { get; set; }
        public bool IsOnline { get; set; }
        public bool? IsOn { get; set; }
        public int? Brightness { get; set; }
        public decimal? Temperature { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual DeviceType Type { get; set; }
        public virtual Room Room { get; set; }
    }
}