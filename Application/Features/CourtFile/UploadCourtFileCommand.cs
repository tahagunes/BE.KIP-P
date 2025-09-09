using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.CourtFile
{
    public class UploadCourtFileCommand : IRequest<IActionResult>
    {
        public required List<IFormFile> Files { get; set; }
    }

    public class UploadCourtFileCommandHandler : IRequestHandler<UploadCourtFileCommand, IActionResult>
    {
        private readonly ICourtFileManager _courtFileManager;

        public UploadCourtFileCommandHandler(ICourtFileManager courtFileManager)
        {
            _courtFileManager = courtFileManager;
        }

        public async Task<IActionResult> Handle(UploadCourtFileCommand request, CancellationToken cancellationToken)
        {
            var result = await _courtFileManager.UploadCourtFileAsync(request);
            return result;
        }
    }
}