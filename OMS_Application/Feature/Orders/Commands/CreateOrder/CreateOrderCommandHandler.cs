using AutoMapper;
using MediatR;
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

namespace OMS_Application.Feature.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ResultResponse<OrderDto>>
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateOrderCommandHandler(IRepository<Product> productRepository, IRepository<Order> orderRepository, IRepository<User> userRepository, IUnitOfWork unitOfWork, IMapper mapper) 
        { 
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResultResponse<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (user == null || user.IsDeleted)
            {
                return new ResultResponse<OrderDto>
                {
                    StatusCode = OMS_Domain.Enums.AppStatusCodesEnum.NotFound,
                    Message = "User not found"
                };
             }

            var address = request.ShippingAddress ?? user.Address;

            if (string.IsNullOrWhiteSpace(address))
                return ResultResponse<OrderDto>.InvalidData("Shipping address is required");

            var quantities = request.Items.GroupBy(i => i.ProductId).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

            var ids = quantities.Keys.ToList();

            var products = await _productRepository.ListAsync(p => ids.Contains(p.Id) && !p.IsDeleted);

            if (products.Count != ids.Count)
            {
                var found = products.Select(p => p.Id).ToHashSet();
                var missing = ids.First(id => !found.Contains(id));
                return ResultResponse<OrderDto>.NotFound($"Product {missing} not found");
            }

            foreach (var product in products)
            {
                if (product.Stock < quantities[product.Id])
                    return ResultResponse<OrderDto>.InvalidData($"Not enough stock for product {product.Id}");
            }

           var order = new Order
            {
                UserId = request.UserId,
                OrderDate = DateTime.UtcNow,
                ShippingAddress = address,
               Status = OrderStatus.Pending,
                TotalAmount = products.Sum(p => p.Price * quantities[p.Id]),
                OrderItems = products.Select(p => new OrderItem
                {
                    ProductId = p.Id,
                    Quantity = quantities[p.Id],
                    UnitPrice = p.Price
                }).ToList()
            };

            foreach (var product in products)
            {
                product.Stock -= quantities[product.Id];
            }

            await _orderRepository.AddAsync(order);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            catch(DbUpdateConcurrencyException)
            {
                return ResultResponse<OrderDto>.Conflict("Concurrency conflict occurred while creating the order");
            }

            var dto = _mapper.Map<OrderDto>(order);

            foreach (var item in dto.OrderItems)
            {
                item.ProductName = products.First(p => p.Id == item.ProductId).Name;
            }

            return new ResultResponse<OrderDto>
            {
                Data = dto,
                StatusCode = AppStatusCodesEnum.Created
            };
        }

    }
}   