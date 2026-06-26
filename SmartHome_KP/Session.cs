using SmartHome_KP.Models;

namespace SmartHome_KP
{
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin =>
            CurrentUser != null && CurrentUser.RoleID == 1;
    }
}