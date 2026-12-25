using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OMS_Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AppStatusCodesEnum
    {
        Success,
        Created,
        NotFound,
        InvalidData,
        SomethingWentWrong,
        Unauthorized,
        Conflict
    }
}
