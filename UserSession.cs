namespace CafeReservation
{
    public static class UserSession
    {
        public static int Id { get; set; }
        public static string FullName { get; set; } = "";
        public static string Login { get; set; } = "";
        public static int RoleId { get; set; }
        public static string RoleName { get; set; } = "";

        public static bool IsAdmin => RoleId == 2;

        public static void Clear()
        {
            Id = 0;
            FullName = "";
            Login = "";
            RoleId = 0;
            RoleName = "";
        }
    }
}