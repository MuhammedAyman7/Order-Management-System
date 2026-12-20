using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Users.Commands.UpdateProduct
{
    public class UpdateUserCommand : IRequest<ResultResponse<UserDto>>
    {
        [JsonIgnore]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [StringLength(20, MinimumLength = 11)]
        public string Phone { get; set; } = null!;

        [MaxLength(500)]
        public string? Address { get; set; }

        [MinLength(8)]
        public string? Password { get; set; }
    }
}
