using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileCourtFile;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileCourtFileController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FileCourtFileController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddCourtFile([FromBody] AddFileCourtFileCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetCourtFiles([FromQuery] GetFileCourtFileCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteCourtFile([FromQuery] DeleteFileCourtFileCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}