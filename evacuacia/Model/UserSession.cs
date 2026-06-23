namespace evacuacia
{
    public static class UserSession
    {
        public static User? CurrentUser { get; set; }

        public static bool IsAuthenticated => CurrentUser != null;
        public static bool IsAdmin => CurrentUser?.Role?.RoleName == "Администратор";   
        public static bool IsDispatcher => CurrentUser?.Role?.RoleName == "Диспетчер";
        public static bool IsDriver => CurrentUser?.Role?.RoleName == "Водитель";
        public static bool IsAccountant => CurrentUser?.Role?.RoleName == "Бухгалтер";

        public static string GetRoleName()
        {
            if (CurrentUser == null || CurrentUser.Role == null)
                return "Неизвестно";

         
            return CurrentUser.Role.RoleName;
        }
    }
}

