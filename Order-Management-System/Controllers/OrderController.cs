using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Feature.Orders.Commands.CreateOrder;
using OMS_Application.Feature.Orders.Commands.UpdateOrderAddress;
using OMS_Application.Feature.Orders.Commands.UpdateOrderStatus;    
using OMS_Application.Feature.Orders.Queries.GetOrderById;
using OMS_Application.Feature.Orders.Queries.GetOrderPaged;
using OMS_Domain.Enums;

namespace Order_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator; 
        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private IActionResult MapResponse<T>(ResultResponse<T> result, int? createdId = null) 
        {
            return result.StatusCode switch
            {
                AppStatusCodesEnum.Success => Ok(result),
                AppStatusCodesEnum.Created => CreatedAtAction(nameof(Get), new { id = createdId }, result),
                AppStatusCodesEnum.InvalidData => BadRequest(result),
                AppStatusCodesEnum.NotFound => NotFound(result),
                AppStatusCodesEnum.Conflict => Conflict(result),
                _ => StatusCode(500, result)
            };
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateOrderCommand createOrderCommand)
        {
            var result = await _mediator.Send(createOrderCommand );
            return MapResponse(result, result.Data?.Id);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
           var result = await _mediator.Send(new GetOrderByIdQuery(id));
            return MapResponse(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _mediator.Send(new GetOrderPagedQuery(new PagedRequest { Page = page, PageSize = pageSize }));
            return MapResponse(result);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return MapResponse(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateOrderAddressCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return MapResponse(result);
        }
    }
}
