using Moq;
using OMS_Application.Feature.Products.Commands.CreateProduct;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Order_Management_System.Tests
{
    public class Producttest
    {
        [Fact]
        public async Task Handle_ValidCommand_AddsProductAndSavesOnce()
        {
            // Arrange
            var mockProduct = new Mock<IRepository<Product>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            Product? captured = null;
            mockProduct.Setup(x => x.AddAsync(It.IsAny<Product>()))
                       .Callback<Product>(p => captured = p)
                       .Returns(Task.CompletedTask);
            

            var command = new CreateProductCommand { Name = "Test", Price = 9.99m, StockQuantity = 10 };
            var handler = new CreateProductCommandHandler(mockProduct.Object, mockUnitOfWork.Object);

            // Act

            var result = await handler.Handle(command, CancellationToken.None);


            // Assert
            Assert.Equal(AppStatusCodesEnum.Created, result.StatusCode);
            Assert.Equal(command.Name,captured.Name);
            Assert.Equal(command.Description,captured.Description);
            Assert.Equal(command.Price, captured.Price);
            Assert.Equal(command.StockQuantity, captured.Stock);
            mockProduct.Verify(x => x.AddAsync(It.IsAny<Product>()), Times.Once);
            mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);

        }
    }
}
