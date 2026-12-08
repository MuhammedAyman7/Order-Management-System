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

namespace OMS_Application.Feature.Products.Queries.GetProductPaged
{
    public class GetProductPagedQueryHandler : IRequestHandler<GetProductPagedQuery, ResultResponse<PagedResponse<ProductDto>>>
    {
        private readonly IRepository<Product> _productRepository;

        public GetProductPagedQueryHandler(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ResultResponse<PagedResponse<ProductDto>>> Handle(GetProductPagedQuery request, CancellationToken cancellationToken)
        {

            var paged = request.PagedRequest;

            paged.Page = paged.Page < 1 ? 1 : Math.Min(paged.Page, 10_000);
 
            paged.PageSize = paged.PageSize < 1 ? 10 : Math.Min(paged.PageSize, 50);

            var Result = await _productRepository.GetPagedAsync(request.PagedRequest, p => !p.IsDeleted);


            var items = Result.Items.Select(p => new ProductDto
            {
                Id = p.Id,
                ProductName = p.Name,
                Price = p.Price,
                Description = p.Description,
                StockQuantity = p.Stock
            }).ToList();

            return ResultResponse<PagedResponse<ProductDto>>.Success(new PagedResponse<ProductDto>
            {
                Items = items,
                Page = Result.Page,
                PageSize = Result.PageSize,
                TotalCount = Result.TotalCount
            });
        }
    }
}

