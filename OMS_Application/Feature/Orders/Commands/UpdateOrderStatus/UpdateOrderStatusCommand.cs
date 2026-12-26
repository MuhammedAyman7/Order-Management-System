using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Orders.Commands.UpdateOrderStatus
{
    public class UpdateOrderStatusCommand : IRequest<ResultResponse<OrderDto>>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public OrderStatus Status { get; set; }
    }
}
