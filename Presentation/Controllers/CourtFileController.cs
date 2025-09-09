using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.CourtFile;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourtFileController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CourtFileController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("upload")]
        public Task<IActionResult> UploadCourtFile([FromForm] List<IFormFile> request)
        {
            return _mediator.Send(new UploadCourtFileCommand
            {
                Files = request
            });
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllCourtFiles([FromQuery] GetCourtFileCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteCourtFile([FromQuery] DeleteCourtFileCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}