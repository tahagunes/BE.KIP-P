using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.Account;
using be.kip.Application.Features.Role;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPut("update-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateRole([FromBody] UpdateRoleCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpDelete("delete-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteRole(DeleteRoleCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpGet("get-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetRoles([FromQuery] GetRoleCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}