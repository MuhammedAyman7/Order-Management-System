using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(int Id) : IRequest<ResultResponse<ProductDto>>;
}
