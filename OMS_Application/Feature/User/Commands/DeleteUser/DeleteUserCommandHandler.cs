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

    namespace OMS_Application.Feature.Users.Commands.DeleteUser
{
        public class DeleteUserCommandHandler: IRequestHandler<DeleteUserCommand, ResultResponse<bool>>
        {
            private readonly IRepository<User> _userRepository;
            private readonly IUnitOfWork _unitOfWork;
            public DeleteUserCommandHandler(IRepository<User> repository , IUnitOfWork unitOfWork)
            {
                _userRepository = repository;
                _unitOfWork = unitOfWork;
            }

            public async Task<ResultResponse<bool>> Handle(DeleteUserCommand request ,CancellationToken cancellationToken)
            {
                var user  = await _userRepository.GetByIdAsync(request.Id);

                if (user == null)
                {
                    return ResultResponse<bool>.NotFound("User not found");
                }
                else if(user.IsDeleted)
                {
                    return ResultResponse<bool>.NotFound("User Already Deleted");
                }

                user.IsDeleted = true;

                user.DeletedAt = DateTime.UtcNow;

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return ResultResponse<bool>.Success(true);

            }

        }
    }
