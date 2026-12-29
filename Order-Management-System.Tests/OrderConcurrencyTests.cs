using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Moq;
using OMS_Application.DTO;
using OMS_Application.Feature.Orders.Commands.UpdateOrderStatus;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using OMS_Infrastructure.Context;
using OMS_Infrastructure.Repositories;

[Trait("Category", "Integration")]
public class OrderConcurrencyTests
{
    [Fact]
    public async Task TwoContexts_UpdatingSameOrder_SecondSaveThrowsConcurrency()
    {
        await WithOrderAsync(async (options, orderId) =>
        {
            await using var ctx1 = new AppDbContext(options);
            await using var ctx2 = new AppDbContext(options);

            // Both writers must read the same version before the first save.
            var first = await ctx1.Orders.SingleAsync(o => o.Id == orderId);
            var second = await ctx2.Orders.SingleAsync(o => o.Id == orderId);

            first.ShippingAddress = "Cairo";
            await ctx1.SaveChangesAsync();

            second.ShippingAddress = "Alexandria";
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => ctx2.SaveChangesAsync());

            await using var verify = new AppDbContext(options);
            var saved = await verify.Orders.AsNoTracking().SingleAsync(o => o.Id == orderId);
            Assert.Equal("Cairo", saved.ShippingAddress);
        });
    }

    [Theory]
    [InlineData(OrderStatus.Shipped, OrderStatus.Cancelled, 90)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Shipped, 100)]
    public async Task CancelVsShip_OnlyWinnerCommitsStatusAndStock(
        OrderStatus winningStatus, OrderStatus losingStatus, int expectedStock)
    {
        await WithOrderAsync(async (options, orderId) =>
        {
            await using var winner = new AppDbContext(options);
            await using var loser = new AppDbContext(options);

            // EF tracking keeps this original version when the losing handler
            // queries the order again. No sleeps or scheduler-dependent race.
            var stale = await loser.Orders
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .SingleAsync(o => o.Id == orderId);
            Assert.Equal(OrderStatus.Processing, stale.Status);
            var productId = Assert.Single(stale.OrderItems).ProductId;

            var first = await Handler(winner).Handle(
                new UpdateOrderStatusCommand { Id = orderId, Status = winningStatus },
                CancellationToken.None);
            Assert.Equal(AppStatusCodesEnum.Success, first.StatusCode);

            var second = await Handler(loser).Handle(
                new UpdateOrderStatusCommand { Id = orderId, Status = losingStatus },
                CancellationToken.None);
            Assert.Equal(AppStatusCodesEnum.Conflict, second.StatusCode);

            // Read persisted values, not the losing context's in-memory changes.
            await using var verify = new AppDbContext(options);
            var saved = await verify.Orders.SingleAsync(o => o.Id == orderId);
            var product = await verify.Products.SingleAsync(p => p.Id == productId);
            Assert.Equal(winningStatus, saved.Status);
            Assert.Equal(expectedStock, product.Stock);
            Assert.Equal(winningStatus == OrderStatus.Cancelled, saved.CancelledAt.HasValue);
        });
    }

    private static UpdateOrderStatusCommandHandler Handler(AppDbContext context)
    {
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<OrderDto>(It.IsAny<Order>())).Returns(new OrderDto());
        return new UpdateOrderStatusCommandHandler(
            new Repository<Order>(context), new UnitOfWork(context), mapper.Object);
    }

    private static async Task WithOrderAsync(
        Func<DbContextOptions<AppDbContext>, int, Task> test)
    {
        // Own a unique database per invocation, including parallel local runs.
        var database = $"OMSDb_Tests_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer($@"Server=(localdb)\MSSQLLocalDB;Database={database};Integrated Security=True;TrustServerCertificate=True;Pooling=False")
            .Options;

        await using var setup = new AppDbContext(options);
        try
        {
            await setup.Database.MigrateAsync();

            var order = new Order
            {
                User = new User
                {
                    FullName = "Concurrency Test",
                    Username = "concurrency-test",
                    Email = "concurrency@example.test",
                    Phone = "01000000000",
                    PasswordHash = "unused-test-value",
                    Role = UserRole.Customer
                },
                ShippingAddress = "Original address",
                Status = OrderStatus.Processing,
                TotalAmount = 100m,
                OrderItems =
                {
                    new OrderItem
                    {
                        Product = new Product { Name = "Test product", Price = 10m, Stock = 90 },
                        UnitPrice = 10m,
                        Quantity = 10
                    }
                }
            };
            setup.Orders.Add(order);
            await setup.SaveChangesAsync();

            await test(options, order.Id);
        }
        finally
        {
            await setup.Database.EnsureDeletedAsync();
        }
    }
}
