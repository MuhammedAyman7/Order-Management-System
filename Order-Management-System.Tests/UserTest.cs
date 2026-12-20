using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Moq;
using OMS_Application.Feature.Users.Commands.CreateUser;
using OMS_Application.Feature.Users.Queries.GetUserById;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System.Linq.Expressions;


namespace Order_Management_System.Tests
{
    public class UserTest
    {

        [Fact]
        public async Task Handle_DuplicateUser_ReturnsConflict_AndDoesNotAdd()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            var mockHasher = new Mock<IPasswordHasher<User>>();
            mockRepo.Setup(x => x.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(new User { Id = 1, Username = "other", Email = "a@a.com" });

            var handler = new CreateUserCommandHandler(mockRepo.Object, mockUow.Object, mockHasher.Object);
            var command = new CreateUserCommand { FullName = "A", Username = "a", Email = "a@a.com", Password = "Passw0rd!", Phone = "01012345678" };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Conflict, result.StatusCode);
            mockRepo.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
            mockUow.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task Handle_ValidCommand_CreatesCustomerWithHashedPassword()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            var mockHasher = new Mock<IPasswordHasher<User>>();
            User? captured = null;
            mockRepo.Setup(x => x.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync((User?)null);
            mockRepo.Setup(x => x.AddAsync(It.IsAny<User>()))
                    .Callback<User>(u => captured = u)
                    .Returns(Task.CompletedTask);
            mockHasher.Setup(x => x.HashPassword(It.IsAny<User>(), "Passw0rd!")).Returns("HASHED");

            var handler = new CreateUserCommandHandler(mockRepo.Object, mockUow.Object, mockHasher.Object);
            var command = new CreateUserCommand { FullName = "A", Username = "a", Email = "a@a.com", Password = "Passw0rd!", Phone = "01012345678" };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Created, result.StatusCode);
            Assert.NotNull(captured);
            Assert.Equal("HASHED", captured.PasswordHash);
            Assert.NotEqual(command.Password, captured.PasswordHash);
            Assert.Equal(UserRole.Customer, captured.Role);
            mockUow.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNotFound()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockMapper = new Mock<IMapper>();
            mockRepo.Setup(x => x.GetByIdAsync(5)).ReturnsAsync((User?)null);

            var handler = new GetUserByIdQueryHandler(mockRepo.Object, mockMapper.Object);

            var result = await handler.Handle(new GetUserByIdQuery(5), CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task GetUserById_DeletedUser_ReturnsNotFound()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockMapper = new Mock<IMapper>();
            mockRepo.Setup(x => x.GetByIdAsync(5)).ReturnsAsync(new User { Id = 5, IsDeleted = true });

            var handler = new GetUserByIdQueryHandler(mockRepo.Object, mockMapper.Object);

            var result = await handler.Handle(new GetUserByIdQuery(5), CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
        }
    }
}