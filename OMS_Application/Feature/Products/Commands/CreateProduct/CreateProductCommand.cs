using MediatR;
using OMS_Application.Common;
using OMS_Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Products.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<ResultResponse<int>>
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal Price { get; set; }
        public required int StockQuantity { get; set; }
    }
}
