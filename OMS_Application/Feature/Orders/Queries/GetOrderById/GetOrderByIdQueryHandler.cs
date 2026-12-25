using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Orders.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, ResultResponse<OrderDto>>
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IMapper _mapper;

        public GetOrderByIdQueryHandler(IRepository<Order> orderRepository, IMapper mapper)
        { 
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<ResultResponse<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdWithIncludesAsync(request.Id,q => q.Include(o => o.OrderItems).ThenInclude(i => i.Product));
            if (order == null)
            {
                return new ResultResponse<OrderDto>
                {
                    Data = null,
                    StatusCode = AppStatusCodesEnum.NotFound
                };
            }

            var orderDto = _mapper.Map<OrderDto>(order);

            return new ResultResponse<OrderDto>
            {
                Data = orderDto,
                StatusCode = AppStatusCodesEnum.Success

            };
        }

    }
}