using System;

namespace SmartHome_KP.Models
{
    public class User
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public int RoleID { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }

        public virtual Role Role { get; set; }
    }
}