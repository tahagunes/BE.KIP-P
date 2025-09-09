using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.RoleClaim;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RoleClaimController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RoleClaimController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddRoleClaim([FromBody] AddRoleClaimCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("remove")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> RemoveRoleClaim([FromBody] RemoveRoleClaimCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("update")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateRoleClaim([FromBody] UpdateRoleClaimCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}