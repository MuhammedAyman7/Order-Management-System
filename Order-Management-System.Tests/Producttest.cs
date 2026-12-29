using Moq;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Feature.Products.Commands.CreateProduct;
using OMS_Application.Feature.Products.Commands.DeleteProduct;
using OMS_Application.Feature.Products.Commands.UpdateProduct;
using OMS_Application.Feature.Products.Queries.GetProductById;
using OMS_Application.Feature.Products.Queries.GetProductPaged;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System.Linq.Expressions;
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
            Assert.NotNull(captured);
            Assert.Equal(AppStatusCodesEnum.Created, result.StatusCode);
            Assert.Equal(command.Name, captured.Name);
            Assert.Equal(command.Description, captured.Description);
            Assert.Equal(command.Price, captured.Price);
            Assert.Equal(command.StockQuantity, captured.Stock);
            Assert.NotNull(captured.CreatedAt);
            mockProduct.Verify(x => x.AddAsync(It.IsAny<Product>()), Times.Once);
            mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task HandleValidQuaryGetProduct()
        {
            //Arrange
            var product = new Product
            {
                Id = 3
            };
            var mockProduct = new Mock<IRepository<Product>>();
            mockProduct.Setup(x => x.GetByIdAsync(product.Id)).ReturnsAsync(product);

            var query = new GetProductByIdQuery(product.Id);
            var handler = new GetProductByIdQueryHandler(mockProduct.Object);

            //Act
            var result = await handler.Handle(query, CancellationToken.None);

            //Assert
            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal(query.Id, result.Data.Id);
        }

        [Fact]
        public async Task HandleInValidQuaryGetProduct()
        {
            //Arrange
            var product = new Product
            {
                Id = 3
            };
            var mockProduct = new Mock<IRepository<Product>>();
            mockProduct.Setup(x => x.GetByIdAsync(product.Id)).ReturnsAsync((Product?)null);

            var query = new GetProductByIdQuery(product.Id);
            var handler = new GetProductByIdQueryHandler(mockProduct.Object);

            //Act
            var result = await handler.Handle(query, CancellationToken.None);

            //Assert
            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
        }
        [Fact]
        public async Task Handle_ValidCommand_UpdatesProductAndSavesOnce()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var existing = new Product { Id = 3, Name = "Old", Price = 1m, Stock = 1 };

            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(existing);

            var command = new UpdateProductCommand { Id = 3, Name = "MMMM", Price = 9.99m, StockQuantity = 10 };
            var handler = new UpdateProductCommandHandler(mockRepo.Object, mockUnitOfWork.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal(command.Name, existing.Name);
            Assert.Equal(command.Price, existing.Price);
            Assert.Equal(command.StockQuantity, existing.Stock);
            Assert.NotNull(existing.UpdatedAt);
            mockRepo.Verify(x => x.Update(It.IsAny<Product>()), Times.Never);
            mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_InvalidCommand_ReturnsNotFound_AndDoesNotSave()
        {
            // Arrange
            var mockProduct = new Mock<IRepository<Product>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockProduct.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product?)null);

            var command = new UpdateProductCommand { Id = 9, Name = "MMMM", Price = 9.99m, StockQuantity = 10 };
            var handler = new UpdateProductCommandHandler(mockProduct.Object, mockUnitOfWork.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
            mockProduct.Verify(x => x.Update(It.IsAny<Product>()), Times.Never);
            mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DeletedProduct_ReturnsNotFound_AndDoesNotSave()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var existing = new Product { Id = 3, Name = "Old", Price = 1m, Stock = 1, IsDeleted = true };
            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(existing);
            var command = new UpdateProductCommand { Id = 3, Name = "New", Price = 2m, StockQuantity = 5 };
            var handler = new UpdateProductCommandHandler(mockRepo.Object, mockUnitOfWork.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
            mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ValidCommand_SoftDeletesProductAndSavesOnce()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var existing = new Product { Id = 3, Name = "Old", Price = 1m, Stock = 1 };
            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(existing);
            var handler = new DeleteProductCommandHandler(mockRepo.Object, mockUnitOfWork.Object);

            // Act
            var result = await handler.Handle(new DeleteProductCommand(3), CancellationToken.None);

            // Assert
            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.True(existing.IsDeleted);
            Assert.NotNull(existing.DeletedAt);
            mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_AlreadyDeletedProduct_ReturnsNotFound_AndDoesNotSave()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var existing = new Product
            {
                Id = 3,
                Name = "Old",
                Price = 1m,
                Stock = 1,
                IsDeleted = true,
                DeletedAt = DateTime.UtcNow
            };
            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(existing);
            var handler = new DeleteProductCommandHandler(mockRepo.Object, mockUnitOfWork.Object);

            // Act
            var result = await handler.Handle(new DeleteProductCommand(3), CancellationToken.None);

            // Assert
            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
            mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
        [Fact]
        public async Task Handle_ValidQuery_ReturnsPagedProducts()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            var paged = new PagedResponse<Product>
            {
                Items = new List<Product>
        {
            new Product { Id = 1, Name = "A", Price = 1m, Stock = 1 },
            new Product { Id = 2, Name = "B", Price = 2m, Stock = 2 }
        },
                Page = 1,
                PageSize = 2,
                TotalCount = 2
            };
            mockRepo.Setup(x => x.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<Expression<Func<Product, bool>>>()))
                    .ReturnsAsync(paged);

            var handler = new GetProductPagedQueryHandler(mockRepo.Object);

            // Act
            var result = await handler.Handle(
                new GetProductPagedQuery(new PagedRequest { Page = 1, PageSize = 2 }),
                CancellationToken.None);

            // Assert
            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal(2, result.Data.Items.Count);
            Assert.Equal(2, result.Data.TotalCount);
        }

        [Fact]
        public async Task Handle_PageSizeAboveMax_ClampsTo50()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            mockRepo.Setup(x => x.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<Expression<Func<Product, bool>>>()))
                    .ReturnsAsync(new PagedResponse<Product>());

            var handler = new GetProductPagedQueryHandler(mockRepo.Object);

            // Act
            await handler.Handle(
                new GetProductPagedQuery(new PagedRequest { Page = 1, PageSize = 1000 }),
                CancellationToken.None);

            // Assert
            mockRepo.Verify(x => x.GetPagedAsync(
                It.Is<PagedRequest>(r => r.PageSize == 50),
                It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
        }



        [Fact]
        public async Task Handle_PageBelowOne_ClampsTo1()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            mockRepo.Setup(x => x.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<Expression<Func<Product, bool>>>()))
                    .ReturnsAsync(new PagedResponse<Product>());

            var handler = new GetProductPagedQueryHandler(mockRepo.Object);

            // Act
            await handler.Handle(
                new GetProductPagedQuery(new PagedRequest { Page = 0, PageSize = 10 }),
                CancellationToken.None);

            // Assert
            mockRepo.Verify(x => x.GetPagedAsync(
                It.Is<PagedRequest>(r => r.Page == 1),
                It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
        }

        [Fact]
        public async Task Handle_PageSizeBelowOne_DefaultsTo10()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            mockRepo.Setup(x => x.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<Expression<Func<Product, bool>>>()))
                    .ReturnsAsync(new PagedResponse<Product>());

            var handler = new GetProductPagedQueryHandler(mockRepo.Object);

            // Act
            await handler.Handle(
                new GetProductPagedQuery(new PagedRequest { Page = 1, PageSize = 0 }),
                CancellationToken.None);

            // Assert
            mockRepo.Verify(x => x.GetPagedAsync(
                It.Is<PagedRequest>(r => r.PageSize == 10),
                It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
        }

        [Fact]
        public async Task Handle_PageAboveMax_ClampsTo10000()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<Product>>();
            mockRepo.Setup(x => x.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<Expression<Func<Product, bool>>>()))
                    .ReturnsAsync(new PagedResponse<Product>());

            var handler = new GetProductPagedQueryHandler(mockRepo.Object);

            // Act
            await handler.Handle(
                new GetProductPagedQuery(new PagedRequest { Page = 999999999, PageSize = 10 }),
                CancellationToken.None);

            // Assert
            mockRepo.Verify(x => x.GetPagedAsync(
                It.Is<PagedRequest>(r => r.Page == 10_000),
                It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
        }

        [Fact]
        public void TotalPages_PageSizeZero_ReturnsZero()
        {
            var response = new PagedResponse<Product> { TotalCount = 10, PageSize = 0 };

            Assert.Equal(0, response.TotalPages);
        }



    }
}