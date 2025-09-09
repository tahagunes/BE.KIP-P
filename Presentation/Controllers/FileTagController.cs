using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileTag;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FileTagController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FileTagController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddFileTag([FromBody] AddFileTagCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllFileTags([FromQuery] GetFileTagCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpDelete("delete")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteFileTag([FromQuery] DeleteFileTagCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}