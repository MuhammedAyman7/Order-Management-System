using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using OMS_Domain.Rules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Orders.Commands.UpdateOrderAddress
{
    public class UpdateOrderAddressCommandHandler : IRequestHandler<UpdateOrderAddressCommand, ResultResponse<OrderDto>>
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateOrderAddressCommandHandler(IRepository<Order> orderRepository , IUnitOfWork unitOfWork , IMapper mapper) 
        { 
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResultResponse<OrderDto>> Handle(UpdateOrderAddressCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdWithIncludesAsync(
                        request.Id,
                        q => q.Include(o => o.OrderItems).ThenInclude(i => i.Product));

            if (order == null)
            {
                return ResultResponse<OrderDto>.NotFound("Order not found");
            }

            if (!OrderStatusRules.CanChangeAddress(order.Status))
            {
                return ResultResponse<OrderDto>.InvalidData("Order cannot be updated in its current status");
            }

            order.ShippingAddress = request.ShippingAddress;
            order.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResultResponse<OrderDto>.Conflict("The order was modified by another request, please try again.");
            }

            var result = _mapper.Map<OrderDto>(order);

            return ResultResponse<OrderDto>.Success(result);
        }
    }
}



