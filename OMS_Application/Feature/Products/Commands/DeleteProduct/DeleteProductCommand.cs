using MediatR;
using OMS_Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Feature.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(int Id) : IRequest<ResultResponse<bool>>;
}
