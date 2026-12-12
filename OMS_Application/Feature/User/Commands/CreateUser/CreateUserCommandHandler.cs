using MediatR;
using Microsoft.AspNetCore.Identity;
using OMS_Application.Common;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ResultResponse<int>>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<User> _passwordHasher;

        public CreateUserCommandHandler(IRepository<User> userRepository , IUnitOfWork unitOfWork , IPasswordHasher<User> passwordHasher) 
        { 
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<ResultResponse<int>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var userExists = await _userRepository
                .AnyAsync(x => x.Username == request.Username || x.Email == request.Email,cancellationToken);

            if (userExists)
            {
                return new ResultResponse<int>
                {
                    Data = 0,
                    StatusCode = OMS_Domain.Enums.AppStatusCodesEnum.Conflict
                };
            }

            var newUser = new User
            {
                FullName = request.FullName,
                Username = request.Username,
                Email = request.Email,
                Role = UserRole.Customer,
                Phone = request.Phone,
                Address = request.Address,
                CreatedAt = DateTime.UtcNow
            };

            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, request.Password);

            await _userRepository.AddAsync(newUser);

            await _unitOfWork.SaveChangesAsync();

            return new ResultResponse<int>
            {
                Data = newUser.Id,
                StatusCode = AppStatusCodesEnum.Created

            };
        }

    }
}