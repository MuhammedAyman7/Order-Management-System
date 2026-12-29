using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Moq;
using OMS_Application.Common;
using OMS_Application.Common.Exceptions;
using OMS_Application.DTO;
using OMS_Application.Feature.Users.Commands.CreateUser;
using OMS_Application.Feature.Users.Commands.DeleteUser;
using OMS_Application.Feature.Users.Commands.UpdateProduct;
using OMS_Application.Feature.Users.Queries.GetUserById;
using OMS_Application.Feature.Users.Queries.GetUsersPaged;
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
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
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
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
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
        [Fact]
        public async Task Handle_ValidQuery_ReturnsPagedUsers()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockMapper = new Mock<IMapper>();

            var paged = new PagedResponse<User>
            {
                Items = new List<User>
        {
            new User { Id = 1, FullName = "A" },
            new User { Id = 2, FullName = "B" }
        },
                Page = 1,
                PageSize = 10,
                TotalCount = 5
            };

            Expression<Func<User, bool>>? capturedFilter = null;

            mockRepo.Setup(x => x.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<Expression<Func<User, bool>>>()))
                    .Callback<PagedRequest, Expression<Func<User, bool>>>((_, f) => capturedFilter = f)
                    .ReturnsAsync(paged);

            mockMapper.Setup(m => m.Map<List<UserDto>>(It.IsAny<List<User>>()))
                      .Returns(new List<UserDto>
                      {
                  new UserDto { Id = 1, FullName = "A" },
                  new UserDto { Id = 2, FullName = "B" }
                      });

            var handler = new GetUsersPagedQueryHandler(mockRepo.Object, mockMapper.Object);

            var result = await handler.Handle(
                new GetUsersPagedQuery(new PagedRequest { Page = 1, PageSize = 10 }),
                CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal(2, result.Data.Items.Count);
            Assert.Equal(5, result.Data.TotalCount);
            Assert.Equal(1, result.Data.TotalPages);

            var deleted = new User { Id = 3, IsDeleted = true };
            Assert.False(capturedFilter!.Compile()(deleted));

            mockRepo.Verify(x => x.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<Expression<Func<User, bool>>>()), Times.Once);
        }
        [Fact]
        public async Task DeleteUser_ValidId_SoftDeletesAndSavesOnce()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            var existing = new User { Id = 3, Username = "a", Email = "a@a.com" };
            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(existing);

            var handler = new DeleteUserCommandHandler(mockRepo.Object, mockUow.Object);

            var result = await handler.Handle(new DeleteUserCommand(3), CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.True(existing.IsDeleted);
            Assert.NotNull(existing.DeletedAt);
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteUser_MissingUser_ReturnsNotFound_AndDoesNotSave()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            mockRepo.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((User?)null);

            var handler = new DeleteUserCommandHandler(mockRepo.Object, mockUow.Object);

            var result = await handler.Handle(new DeleteUserCommand(9), CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task DeleteUser_AlreadyDeleted_ReturnsNotFound_AndDoesNotSave()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            mockRepo.Setup(x => x.GetByIdAsync(3))
                    .ReturnsAsync(new User { Id = 3, IsDeleted = true, DeletedAt = DateTime.UtcNow });

            var handler = new DeleteUserCommandHandler(mockRepo.Object, mockUow.Object);

            var result = await handler.Handle(new DeleteUserCommand(3), CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.NotFound, result.StatusCode);
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
        [Fact]
        public async Task UpdateUser_ValidCommand_UpdatesFieldsAndSavesOnce()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            var mockHasher = new Mock<IPasswordHasher<User>>();
            var mockMapper = new Mock<IMapper>();

            var existing = new User { Id = 3, FullName = "Old", Phone = "0100", Address = "Cairo" };
            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(existing);
            mockMapper.Setup(m => m.Map<UserDto>(It.IsAny<User>())).Returns(new UserDto { Id = 3 });

            var handler = new UpdateUserCommandHandler(mockRepo.Object, mockUow.Object, mockHasher.Object, mockMapper.Object);
            var command = new UpdateUserCommand { Id = 3, FullName = "New", Phone = "0111", Address = "Giza" };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal("New", existing.FullName);
            Assert.Equal("0111", existing.Phone);
            Assert.Equal("Giza", existing.Address);
            Assert.NotNull(existing.UpdatedAt);
            mockHasher.Verify(x => x.HashPassword(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_WithPassword_HashesNewPassword()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            var mockHasher = new Mock<IPasswordHasher<User>>();
            var mockMapper = new Mock<IMapper>();

            var existing = new User { Id = 3, PasswordHash = "OLDHASH" };
            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(existing);
            mockHasher.Setup(x => x.HashPassword(existing, "NewPass1!")).Returns("NEWHASH");
            mockMapper.Setup(m => m.Map<UserDto>(It.IsAny<User>())).Returns(new UserDto { Id = 3 });

            var handler = new UpdateUserCommandHandler(mockRepo.Object, mockUow.Object, mockHasher.Object, mockMapper.Object);
            var command = new UpdateUserCommand { Id = 3, FullName = "A", Phone = "0111", Password = "NewPass1!" };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.Success, result.StatusCode);
            Assert.Equal("NEWHASH", existing.PasswordHash);
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_MissingOrDeleted_ReturnsNotFound_AndDoesNotSave()
        {
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            var mockHasher = new Mock<IPasswordHasher<User>>();
            var mockMapper = new Mock<IMapper>();

            mockRepo.Setup(x => x.GetByIdAsync(3)).ReturnsAsync((User?)null);
            mockRepo.Setup(x => x.GetByIdAsync(4)).ReturnsAsync(new User { Id = 4, IsDeleted = true });

            var handler = new UpdateUserCommandHandler(mockRepo.Object, mockUow.Object, mockHasher.Object, mockMapper.Object);

            var missing = await handler.Handle(new UpdateUserCommand { Id = 3, FullName = "A", Phone = "1" }, CancellationToken.None);
            var deleted = await handler.Handle(new UpdateUserCommand { Id = 4, FullName = "A", Phone = "1" }, CancellationToken.None);

            Assert.Equal(AppStatusCodesEnum.NotFound, missing.StatusCode);
            Assert.Equal(AppStatusCodesEnum.NotFound, deleted.StatusCode);
            mockUow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DuplicateOnSave_ReturnsConflict()
        {
            // Arrange
            var mockRepo = new Mock<IRepository<User>>();
            var mockUow = new Mock<IUnitOfWork>();
            var mockHasher = new Mock<IPasswordHasher<User>>();

            mockRepo
                .Setup(r => r.FirstOrDefaultAsync(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null)
                .Verifiable();

            mockUow
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DuplicateEntryException("Duplicate entry", new Exception()));

            var handler = new CreateUserCommandHandler(mockRepo.Object, mockUow.Object, mockHasher.Object);

            // Act
            var result = await handler.Handle(
                new CreateUserCommand
                {
                    FullName = "A",
                    Phone = "1",
                    Username = "a",
                    Email = "a@a.com",
                    Password = "Password1"
                },
                CancellationToken.None);

            // Assert
            Assert.Equal(AppStatusCodesEnum.Conflict, result.StatusCode);
            mockRepo.Verify();
            mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}