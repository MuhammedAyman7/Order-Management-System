using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, ResultResponse<UserDto>>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IMapper _mapper;

        public GetUserByIdQueryHandler(IRepository<User> userRepository, IMapper mapper)
        { 
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<ResultResponse<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);

            if (user == null || user.IsDeleted)
            {
                return new ResultResponse<UserDto>
                {
                    Data = null,
                    StatusCode = AppStatusCodesEnum.NotFound
                };
            }

            var userDto = _mapper.Map<UserDto>(user);

            return new ResultResponse<UserDto>
            {
                Data = userDto,
                StatusCode = AppStatusCodesEnum.Success

            };
        }

    }
}