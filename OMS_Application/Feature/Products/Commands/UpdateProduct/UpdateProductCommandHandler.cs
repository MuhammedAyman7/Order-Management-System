using MediatR;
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

namespace OMS_Application.Feature.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ResultResponse<ProductDto>>
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProductCommandHandler(IRepository<Product> productRepository , IUnitOfWork unitOfWork) 
        { 
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultResponse<ProductDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);


            if (product == null || product.IsDeleted)
            {
                return ResultResponse<ProductDto>.NotFound("Product not found");
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Stock = request.StockQuantity;
            product.UpdatedAt = DateTime.UtcNow;
                        
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = new ProductDto
            {
                Id = product.Id,
                ProductName = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.Stock
            };

            return ResultResponse<ProductDto>.Success(result);
        }

    }
}
