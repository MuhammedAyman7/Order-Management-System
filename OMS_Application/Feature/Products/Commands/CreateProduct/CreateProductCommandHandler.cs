using MediatR;
using OMS_Application.Common;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ResultResponse<int>>
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductCommandHandler(IRepository<Product> productRepository , IUnitOfWork unitOfWork) 
        { 
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.StockQuantity,
                CreatedAt = DateTime.UtcNow,
            };

            await _productRepository.AddAsync(product);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ResultResponse<int>
            {
                Data = product.Id,
                StatusCode = OMS_Domain.Enums.AppStatusCodesEnum.Created

            };
        }

    }
}