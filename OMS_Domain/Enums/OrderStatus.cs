using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OMS_Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OrderStatus
    {
        Pending = 0,
        Processing = 1,
        Shipped = 2,
        OutForDelivery = 3,
        Delivered = 4,
        Cancelled = 5
    }
}
