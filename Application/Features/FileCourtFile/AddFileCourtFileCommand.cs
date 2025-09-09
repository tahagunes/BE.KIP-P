using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.FileCourtFile
{
    public class AddFileCourtFileCommand : IRequest<IActionResult>
    {
        public required Guid FileId { get; set; }
        public required Guid CourtFileId { get; set; }
    }
    public class AddFileCourtFileCommandHandler : IRequestHandler<AddFileCourtFileCommand, IActionResult>
    {
        private readonly IFileCourtFileManager _fileCourtFileManager;
        public AddFileCourtFileCommandHandler(IFileCourtFileManager fileCourtFileManager)
        {
            _fileCourtFileManager = fileCourtFileManager;
        }

        public async Task<IActionResult> Handle(AddFileCourtFileCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileCourtFileManager.AddFileCourtFileAsync(request);
            return result;
        }
    }
}