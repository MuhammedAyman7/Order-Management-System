using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Domain.Rules
{
    public static class OrderStatusRules
    {
        public static bool CanChange(OrderStatus current, OrderStatus next)
        {
            return current switch
            {
                OrderStatus.Pending => next is OrderStatus.Processing or OrderStatus.Cancelled,
                OrderStatus.Processing => next is OrderStatus.Shipped or OrderStatus.Cancelled,
                OrderStatus.Shipped => next is OrderStatus.OutForDelivery,
                OrderStatus.OutForDelivery => next is OrderStatus.Delivered,
                _ => false
            };
        }

        public static bool CanChangeAddress(OrderStatus status)
        {
            return status == OrderStatus.Pending
                || status == OrderStatus.Processing
                || status == OrderStatus.Shipped;
        }
    }
}
