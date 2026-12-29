using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Users.Commands.UpdateProduct
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, ResultResponse<UserDto>>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UpdateUserCommandHandler(IRepository<User> userRepository , IUnitOfWork unitOfWork, IPasswordHasher<User> passwordHasher, IMapper mapper) 
        { 
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
        }

        public async Task<ResultResponse<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);


            if (user == null || user.IsDeleted)
            {
                return ResultResponse<UserDto>.NotFound("User not found");
            }

            user.FullName = request.FullName;
            user.Phone = request.Phone;
            user.Address = request.Address;
            if (!string.IsNullOrEmpty(request.Password))
            {
                // Assuming you have a password hasher service
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            }
            user.UpdatedAt = DateTime.UtcNow;
                        
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = _mapper.Map<UserDto>(user);

            return ResultResponse<UserDto>.Success(dto);
        }

    }
}
