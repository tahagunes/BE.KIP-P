using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.File;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]
    public class DecisionFileController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DecisionFileController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("upload")]
        // [Authorize(Policy = "AdminOnly")]
        public Task<IActionResult> UploadFile([FromForm] List<IFormFile> request)
        {
            return _mediator.Send(new UploadFileCommand
            {
                Files = request
            });
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllFiles([FromQuery] GetFileCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpDelete("delete")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteFile([FromQuery] DeleteFileCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpGet("get-by-tag")]
        public async Task<IActionResult> GetFilesByTag([FromQuery] GetFileByTagCommand request)
        {
            return await _mediator.Send(request);
        }

    }
}