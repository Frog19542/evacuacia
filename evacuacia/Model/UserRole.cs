using System.Collections.Generic;

namespace evacuacia
{
    public class UserRole
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Permissions { get; set; }

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}