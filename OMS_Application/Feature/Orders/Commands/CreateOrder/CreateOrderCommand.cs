using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using System.ComponentModel.DataAnnotations;

namespace OMS_Application.Feature.Orders.Commands.CreateOrder
{
    public class CreateOrderCommand : IRequest<ResultResponse<OrderDto>>
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreateOrderItemDto> Items { get; set; } = new();

        [MaxLength(500)]
        public string? ShippingAddress { get; set; }
    }

    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}