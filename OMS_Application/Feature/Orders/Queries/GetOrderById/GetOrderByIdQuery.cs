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

namespace OMS_Application.Feature.Orders.Queries.GetOrderById
{
    public record GetOrderByIdQuery(int Id) : IRequest<ResultResponse<OrderDto>>;
}
