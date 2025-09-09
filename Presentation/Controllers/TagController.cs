using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.Tag;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TagController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TagController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddTag([FromBody] AddTagCommand request)
        {
            return await _mediator.Send(request);
        }
        [HttpGet("get")]
        public async Task<IActionResult> GetAllTags([FromQuery] GetTagCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpGet("get-hierarchical")]
        public async Task<IActionResult> GetHierarchicalTags([FromQuery] GetHierarchicalTagCommand request)
        {
            return await _mediator.Send(request);
        }
        [HttpDelete("delete/{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteTag([FromRoute] Guid id)
        {
            var request = new DeleteTagCommand { Id = id };
            return await _mediator.Send(request);
        }

        [HttpGet("get-up-relative-hierarchical-tags")]
        public async Task<IActionResult> GetUpRelativeHierarchicalTags([FromQuery] GetUpRelativeHierarchicalTagsCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("update")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateTag([FromBody] UpdateTagCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}