namespace WHMsystemBLL
{
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; }

        // computed attribute
        public static bool IsLoggedIn => UserId > 0;

        public static void Clear()
        {
            UserId = 0;
            Username = null;
            Role = null;
        }
    }
}
