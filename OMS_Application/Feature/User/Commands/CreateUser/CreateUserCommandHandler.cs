using MediatR;
using Microsoft.AspNetCore.Identity;
using OMS_Application.Common;
using OMS_Application.Common.Exceptions;
using OMS_Application.DTO;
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
            var userExists = await _userRepository.FirstOrDefaultAsync(
                x => !x.IsDeleted && (x.Username == request.Username || x.Email == request.Email),
                cancellationToken);
            if (userExists is not null)
            {
                var message = string.Equals(userExists.Email, request.Email, StringComparison.OrdinalIgnoreCase)
                    ? "Email is already registered"
                    : "Username is already taken";
                return new ResultResponse<int>
                {
                    Message = message,
                    StatusCode = AppStatusCodesEnum.Conflict
                };
            }

            var newUser = new User
            {
                FullName = request.FullName,
                Username = request.Username,
                Email = request.Email,
                Role = request.Role ?? UserRole.Customer,
                Phone = request.Phone,
                Address = request.Address,
                CreatedAt = DateTime.UtcNow
            };

            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, request.Password);

            await _userRepository.AddAsync(newUser);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DuplicateEntryException)
            {
                return ResultResponse<int>.Conflict("Email or username already exists");
            }

            return new ResultResponse<int>
            {
                Data = newUser.Id,
                StatusCode = AppStatusCodesEnum.Created

            };
        }

    }
}