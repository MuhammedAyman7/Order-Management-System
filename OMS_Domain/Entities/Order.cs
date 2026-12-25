using OMS_Domain.Entities.Base;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Domain.Entities
{
    public class Order : AuditableEntity
    {
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal TotalAmount { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string ShippingAddress { get; set; } = null!;
        public DateTime? CancelledAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public bool CanChangeStatusTo(OrderStatus next)
        {
            return Status switch
            {
                OrderStatus.Pending => next is OrderStatus.Processing or OrderStatus.Cancelled,
                OrderStatus.Processing => next is OrderStatus.Shipped or OrderStatus.Cancelled,
                OrderStatus.Shipped => next is OrderStatus.OutForDelivery,
                OrderStatus.OutForDelivery => next is OrderStatus.Delivered,
                _ => false
            };
        }
    }
}
