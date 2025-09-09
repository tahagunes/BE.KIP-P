using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.UserRole;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserRoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserRoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-user-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAllUserRoles([FromQuery] GetUserRoleCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddUserRole([FromBody] AddUserRoleCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("remove")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> RemoveUserRole([FromBody] RemoveUserRoleCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}