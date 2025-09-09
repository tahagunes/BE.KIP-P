using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.FileCourtFile
{
    public class GetFileCourtFileCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? FileId { get; set; }
        public Guid? CourtFileId { get; set; }
    }
    public class GetFileCourtFileCommandHandler : IRequestHandler<GetFileCourtFileCommand, IActionResult>
    {
        private readonly IFileCourtFileManager _fileCourtFileManager;

        public GetFileCourtFileCommandHandler(IFileCourtFileManager fileCourtFileManager)
        {
            _fileCourtFileManager = fileCourtFileManager;
        }

        public async Task<IActionResult> Handle(GetFileCourtFileCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileCourtFileManager.GetAllFileCourtFilesAsync(request);
            return new OkObjectResult(result);
        }
    }
}