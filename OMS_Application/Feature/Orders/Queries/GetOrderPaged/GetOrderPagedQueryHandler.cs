using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace OMS_Application.Feature.Orders.Queries.GetOrderPaged
{
    public class GetOrderPagedQueryHandler : IRequestHandler<GetOrderPagedQuery, ResultResponse<PagedResponse<OrderSummaryDto>>>
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IMapper _mapper;
        public GetOrderPagedQueryHandler(IRepository<Order> orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<ResultResponse<PagedResponse<OrderSummaryDto>>> Handle(GetOrderPagedQuery request, CancellationToken cancellationToken)
        {

            var paged = request.PagedRequest;

            paged.Page = paged.Page < 1 ? 1 : Math.Min(paged.Page, 10_000);
 
            paged.PageSize = paged.PageSize < 1 ? 10 : Math.Min(paged.PageSize, 50);

            var result = await _orderRepository.GetPagedAsync(request.PagedRequest);

            var items = _mapper.Map<List<OrderSummaryDto>>(result.Items);

            return ResultResponse<PagedResponse<OrderSummaryDto>>.Success(new PagedResponse<OrderSummaryDto>
            {
                Items = items,
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            });
        }
    }
}

