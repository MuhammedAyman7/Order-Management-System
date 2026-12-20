using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace OMS_Application.Feature.Users.Queries.GetUsersPaged
{
    public class GetUsersPagedQueryHandler : IRequestHandler<GetUsersPagedQuery, ResultResponse<PagedResponse<UserDto>>>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IMapper _mapper;
        public GetUsersPagedQueryHandler(IRepository<User> userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<ResultResponse<PagedResponse<UserDto>>> Handle(GetUsersPagedQuery request, CancellationToken cancellationToken)
        {

            var paged = request.PagedRequest;

            paged.Page = paged.Page < 1 ? 1 : Math.Min(paged.Page, 10_000);
 
            paged.PageSize = paged.PageSize < 1 ? 10 : Math.Min(paged.PageSize, 50);

            var result = await _userRepository.GetPagedAsync(request.PagedRequest, p => !p.IsDeleted);

            var items = _mapper.Map<List<UserDto>>(result.Items);

            return ResultResponse<PagedResponse<UserDto>>.Success(new PagedResponse<UserDto>
            {
                Items = items,
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            });
        }
    }
}

