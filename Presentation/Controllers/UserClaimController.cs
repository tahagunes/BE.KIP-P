using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.RoleClaim;
using be.kip.Application.Features.UserClaim;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserClaimController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserClaimController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddUserClaim([FromBody] AddUserClaimCommand request)
        {
            return await _mediator.Send(request);
        }
        [HttpPost("remove")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> RemoveUserClaim([FromBody] RemoveUserClaimCommand request)
        {
            return await _mediator.Send(request);
        }
        [HttpPost("update")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateUserClaim([FromBody] UpdateUserClaimCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}