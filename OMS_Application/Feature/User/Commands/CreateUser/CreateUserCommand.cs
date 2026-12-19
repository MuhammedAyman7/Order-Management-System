using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Users.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<ResultResponse<int>>
    {
        [Required]
        [MaxLength(100)]
        public required string FullName { get; set; }
        [Required]
        [MaxLength(50)]
        public required string Username { get; set; }
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public required string Email { get; set; }
        [Required]
        [MinLength(8)]
        public required string Password { get; set; }
        [Required]
        [StringLength(20, MinimumLength = 10)]
        public required string Phone { get; set; }
        [MaxLength(500)]
        public string? Address { get; set; } = null;
        public UserRole? Role { get; set; }

    }
}
