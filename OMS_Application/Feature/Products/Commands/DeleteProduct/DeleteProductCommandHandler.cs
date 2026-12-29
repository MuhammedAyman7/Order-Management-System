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

    namespace OMS_Application.Feature.Products.Commands.DeleteProduct
    {
        public class DeleteProductCommandHandler: IRequestHandler<DeleteProductCommand, ResultResponse<bool>>
        {
            private readonly IRepository<Product> _productRepository;
            private readonly IUnitOfWork _unitOfWork;
            public DeleteProductCommandHandler(IRepository<Product> repository , IUnitOfWork unitOfWork)
            {
                _productRepository = repository;
                _unitOfWork = unitOfWork;
            }

            public async Task<ResultResponse<bool>> Handle(DeleteProductCommand request ,CancellationToken cancellationToken)
            {
                var product = await _productRepository.GetByIdAsync(request.Id);

                if (product == null)
                {
                    return ResultResponse<bool>.NotFound("Product not found");
                }
                else if(product.IsDeleted)
                {
                    return ResultResponse<bool>.NotFound("Product Already Deleted");
                }

                product.IsDeleted = true;

                product.DeletedAt = DateTime.UtcNow;

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return ResultResponse<bool>.Success(true);

            }

        }
    }
