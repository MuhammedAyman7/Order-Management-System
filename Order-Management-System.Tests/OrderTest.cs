using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Moq;
using OMS_Application.DTO;
using OMS_Application.Feature.Orders.Commands.UpdateOrder;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;

namespace Order_Management_System.Tests
{
    public class OrderTest
    {
        private readonly Mock<IRepository<Order>> _orderRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UpdateOrderCommandHandler _handler;

        public OrderTest()
        {
            _orderRepositoryMock = new Mock<IRepository<Order>>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();

            _mapperMock
                .Setup(m => m.Map<OrderDto>(It.IsAny<Order>()))
                .Returns(new OrderDto());

            _handler = new UpdateOrderCommandHandler(
                _orderRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object);
        }

        private static Order CreateOrder(OrderStatus status)
        {
            return new Order
            {
                Id = 1,
                Status = status,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = 10,
                        Quantity = 2,
                        Product = new Product { Id = 10, Stock = 5 }
                    }
                }
            };
        }

        private void SetupOrder(Order? order)
        {
            _orderRepositoryMock
                .Setup(r => r.GetByIdWithIncludesAsync(
                    It.IsAny<int>(),
                    It.IsAny<Func<IQueryable<Order>, IQueryable<Order>>>()))
                .ReturnsAsync(order);
        }
        [Fact]
        public async Task Handle_OrderNotFound_ReturnsNotFound()
        {
            SetupOrder(null);

            var result = await _handler.Handle(
                new UpdateOrderCommand { Id = 1, Status = OrderStatus.Processing },
                CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task Handle_TerminalStatus_ReturnsInvalidData()
        {
            SetupOrder(CreateOrder(OrderStatus.Delivered));

            var result = await _handler.Handle(
                new UpdateOrderCommand { Id = 1, Status = OrderStatus.Cancelled },
                CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.InvalidData, result.StatusCode);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task Handle_ValidTransition_UpdatesStatusAndSaves()
        {
            var order = CreateOrder(OrderStatus.Pending);
            SetupOrder(order);

            var result = await _handler.Handle(
                new UpdateOrderCommand { Id = 1, Status = OrderStatus.Processing },
                CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal(OrderStatus.Processing, order.Status);
            Assert.NotNull(order.UpdatedAt);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task Handle_Cancelled_RestoresStockAndSetsCancelledAt()
        {
            var order = CreateOrder(OrderStatus.Pending);
            var product = order.OrderItems.First().Product;
            var stockBefore = product.Stock;
            SetupOrder(order);

            var result = await _handler.Handle(
                new UpdateOrderCommand { Id = 1, Status = OrderStatus.Cancelled },
                CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal(OrderStatus.Cancelled, order.Status);
            Assert.NotNull(order.CancelledAt);
            Assert.Equal(stockBefore + 2, product.Stock);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_Delivered_SetsDeliveredAt()
        {
            var order = CreateOrder(OrderStatus.OutForDelivery);
            SetupOrder(order);

            var result = await _handler.Handle(
                new UpdateOrderCommand { Id = 1, Status = OrderStatus.Delivered },
                CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.NotNull(order.DeliveredAt);
        }

        [Fact]
        public async Task Handle_ConcurrencyConflict_ReturnsConflict()
        {
            SetupOrder(CreateOrder(OrderStatus.Pending));
            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync())
                .ThrowsAsync(new DbUpdateConcurrencyException());

            var result = await _handler.Handle(
                new UpdateOrderCommand { Id = 1, Status = OrderStatus.Processing },
                CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Conflict, result.StatusCode);
        }
    }
}