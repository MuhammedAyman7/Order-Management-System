using Microsoft.EntityFrameworkCore;
using OMS_Domain.Entities;
using OMS_Infrastructure.Context;

public class OrderConcurrencyTests
{
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=OMSDb;Trusted_Connection=True;MultipleActiveResultSets=true";

    private static DbContextOptions<AppDbContext> Options() =>
        new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

    [Fact]
    public async Task TwoContexts_UpdatingSameOrder_SecondSaveThrowsConcurrency()
    {
        var options = Options();
        int orderId;

        // Arrange: seed one order
        await using (var seed = new AppDbContext(options))
        {
            var userId = await seed.Users.Select(u => u.Id).FirstAsync();

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                ShippingAddress = "Test"
            };

            seed.Orders.Add(order);
            await seed.SaveChangesAsync();
            orderId = order.Id;
        }

        try
        {
            await using var ctx1 = new AppDbContext(options);
            await using var ctx2 = new AppDbContext(options);

            var first = await ctx1.Orders.FirstAsync(o => o.Id == orderId);
            var second = await ctx2.Orders.FirstAsync(o => o.Id == orderId);

            first.ShippingAddress = "Cairo";
            await ctx1.SaveChangesAsync();

            second.ShippingAddress = "Alexandria";

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => ctx2.SaveChangesAsync());
        }
        finally
        {
            await using var cleanup = new AppDbContext(options);
            var created = await cleanup.Orders.FindAsync(orderId);
            if (created is not null)
            {
                cleanup.Orders.Remove(created);
                await cleanup.SaveChangesAsync();
            }
        }
    }
}