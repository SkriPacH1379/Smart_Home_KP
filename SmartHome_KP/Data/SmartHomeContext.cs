using System.Data.Entity;
using SmartHome_KP.Models;

namespace SmartHome_KP.Data
{
    public class SmartHomeContext : DbContext
    {
        public SmartHomeContext() : base("name=SmartHomeContext") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<DeviceType> DeviceTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<DeviceLog> DeviceLogs { get; set; }

    }
}