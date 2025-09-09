using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.FileCourtFile
{
    public class DeleteFileCourtFileCommand : IRequest<IActionResult>
    {
        public required Guid FileId { get; set; }
        public required Guid CourtFileId { get; set; }
    }
    public class DeleteFileCourtFileCommandHandler : IRequestHandler<DeleteFileCourtFileCommand, IActionResult>
    {
        private readonly IFileCourtFileManager _fileCourtFileManager;

        public DeleteFileCourtFileCommandHandler(IFileCourtFileManager fileCourtFileManager)
        {
            _fileCourtFileManager = fileCourtFileManager;
        }

        public async Task<IActionResult> Handle(DeleteFileCourtFileCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileCourtFileManager.DeleteFileCourtFileAsync(request);
            return result;
        }
    }
}