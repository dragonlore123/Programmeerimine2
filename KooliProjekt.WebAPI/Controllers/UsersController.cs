using System.Threading.Tasks;
using KooliProjekt.Application.Features.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class UsersController : AdminApiControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Get")]
        public async Task<IActionResult> Get([FromQuery] GetUserQuery query)
        {
            if (query == null || query.Id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("List/{page}/{pageSize}")]
        public async Task<IActionResult> List(int page, int pageSize, [FromQuery] ListUsersQuery query)
        {
            // Filtrid tulevad query stringist, leht ja lehe suurus aadressist
            query ??= new ListUsersQuery();
            query.Page = page;
            query.PageSize = pageSize;

            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] SaveUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }
    }
}
