using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.DTO
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
        public int UserId { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public DateTime? CancelledAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }
}
