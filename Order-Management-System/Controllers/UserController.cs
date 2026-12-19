using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OMS_Application.Common;
using OMS_Application.DTO;
using OMS_Application.Feature.Users.Commands.CreateUser;
using OMS_Application.Feature.Users.Queries.GetUserById;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System.Data;

namespace Order_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private IActionResult MapResponse<T>(ResultResponse<T> result)
        {
            return result.StatusCode switch
            {
                AppStatusCodesEnum.Success => Ok(result),
                AppStatusCodesEnum.Created => CreatedAtAction(nameof(Get), new { id = result.Data }, result),
                AppStatusCodesEnum.InvalidData => BadRequest(result),
                AppStatusCodesEnum.NotFound => NotFound(result),
                AppStatusCodesEnum.Conflict => Conflict(result),
                _ => StatusCode(500, result)
            };
        }

        [HttpPost]
        public async Task<IActionResult> Register(CreateUserCommand createUserCommand)
        {
            /*  if (!User.IsInRole("Admin"))
                  createUserCommand.Role = UserRole.Customer;*/
            createUserCommand.Role = UserRole.Customer;
            var result = await _mediator.Send(createUserCommand);
            return MapResponse(result);
        }
         
/*[HttpPut("{Id}")]
        public async Task<IActionResult> Put()
        {

            return Ok();
        }*/

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(id));
            return MapResponse(result);
        }

    /*    [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request)
        {
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok();
        }*/
    }
}
