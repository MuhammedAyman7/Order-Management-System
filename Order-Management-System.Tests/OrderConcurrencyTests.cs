using Microsoft.EntityFrameworkCore;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using OMS_Infrastructure.Context;

[Trait("Category", "Integration")]
public class OrderConcurrencyTests
{
    [Fact]
    public async Task TwoContexts_UpdatingSameOrder_SecondSaveThrowsConcurrency()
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
                ShippingAddress = "Original address"
            };
            setup.Orders.Add(order);
            await setup.SaveChangesAsync();

            await using var ctx1 = new AppDbContext(options);
            await using var ctx2 = new AppDbContext(options);

            // Both writers must read the same version before the first save.
            var first = await ctx1.Orders.SingleAsync(o => o.Id == order.Id);
            var second = await ctx2.Orders.SingleAsync(o => o.Id == order.Id);

            first.ShippingAddress = "Cairo";
            await ctx1.SaveChangesAsync();

            second.ShippingAddress = "Alexandria";
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => ctx2.SaveChangesAsync());

            await using var verify = new AppDbContext(options);
            var saved = await verify.Orders.AsNoTracking().SingleAsync(o => o.Id == order.Id);
            Assert.Equal("Cairo", saved.ShippingAddress);
        }
        finally
        {
            await setup.Database.EnsureDeletedAsync();
        }
    }
}
