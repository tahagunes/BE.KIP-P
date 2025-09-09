using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.File
{
    public class UploadFileCommand : IRequest<IActionResult>
    {
        public required List<IFormFile> Files { get; set; }
    }
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, IActionResult>
    {
        private readonly IFileManager _fileManager;
        public UploadFileCommandHandler(IFileManager fileManager)
        {
            _fileManager = fileManager;
        }
        public async Task<IActionResult> Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileManager.UploadFileAsync(request);
            return result;
        }
    }
}