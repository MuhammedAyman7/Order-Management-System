using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Feature.Products.Commands.CreateProduct;
using OMS_Application.Interface;
using OMS_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ResultResponse<ProductDto>>
    {
        private readonly IRepository<Product> _productRepository;

        public GetProductByIdQueryHandler(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ResultResponse<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);

            if (product == null || product.IsDeleted)
            {
                return ResultResponse<ProductDto>.NotFound("not found");
            }

            var result = new ProductDto
            {
                Id = request.Id,
                ProductName = product.Name,
                Price = product.Price,
                Description = product.Description,
                StockQuantity = product.Stock
            };

            return ResultResponse<ProductDto>.Success(result);
        }
    }
}

