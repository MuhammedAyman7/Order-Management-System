using OMS_Domain.Entities.Base;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Domain.Entities
{
    public class User : SoftDeletableEntity
    {
        public string FullName { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public UserRole Role { get; set; }
        public string Phone { get; set; } = null!;
        public string? Address { get; set; }

    }
}
