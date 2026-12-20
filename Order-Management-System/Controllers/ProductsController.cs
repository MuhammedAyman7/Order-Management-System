using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Feature.Products.Commands.CreateProduct;
using OMS_Application.Feature.Products.Commands.DeleteProduct;
using OMS_Application.Feature.Products.Commands.UpdateProduct;
using OMS_Application.Feature.Products.Queries.GetProductById;
using OMS_Application.Feature.Products.Queries.GetProductPaged;
using OMS_Application.Feature.Users.Commands.DeleteUser;
using OMS_Domain.Entities;
using OMS_Domain.Enums;

namespace Order_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator; 
        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private IActionResult MapResponse<T>(ResultResponse<T> result) 
        {
            return result.StatusCode switch
            {
                AppStatusCodesEnum.Success => Ok(result),
                AppStatusCodesEnum.Created => CreatedAtAction(nameof(Get), new { id = result.Data },     result),
                AppStatusCodesEnum.InvalidData => BadRequest(result),
                AppStatusCodesEnum.NotFound => NotFound(result),
                _ => StatusCode(500, result)
            };
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateProductCommand createProductCommand)
        {
            var result = await _mediator.Send(createProductCommand);
            return MapResponse(result);
        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> Put(int Id , UpdateProductCommand updateProduct)
        {
            updateProduct.Id = Id;

            var result = await _mediator.Send(updateProduct);
            return MapResponse(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if(!ModelState.IsValid)
            {
                return MapResponse(new ResultResponse<int> {
                    StatusCode =AppStatusCodesEnum.InvalidData,
                    Message = "Invalid Data" });
            }
            var result = await _mediator.Send(new GetProductByIdQuery(id));
            return MapResponse(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request)
        {
            var result = await _mediator.Send(new GetProductPagedQuery(request));
            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteUserCommand(id));

            if (result.StatusCode == AppStatusCodesEnum.Success)
                return NoContent();

            return NotFound(result.Message);
        }
    }
}
