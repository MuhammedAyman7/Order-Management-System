using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Orders.Queries.GetOrderPaged
{

    public record GetOrderPagedQuery(PagedRequest PagedRequest)
        : IRequest<ResultResponse<PagedResponse<OrderSummaryDto>>>;
}
