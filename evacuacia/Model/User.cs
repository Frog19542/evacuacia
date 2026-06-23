using System;
using System.Collections.Generic;

namespace evacuacia
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public int RoleId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; }

        public virtual UserRole? Role { get; set; } = null!;

        public virtual ICollection<RequestHistory> RequestHistories { get; set; } = new List<RequestHistory>();
    }
}