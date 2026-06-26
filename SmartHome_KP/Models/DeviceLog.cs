using System;

namespace SmartHome_KP.Models
{
    public class DeviceLog
    {
        public long ID { get; set; }
        public int? DeviceID { get; set; }
        public int? UserID { get; set; }
        public DateTime EventTime { get; set; }
        public string EventType { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Description { get; set; }
        public bool IsSuccess { get; set; }
    }
}