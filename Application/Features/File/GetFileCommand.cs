using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.File
{
    public class GetFileCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? Id { get; set; }
        public string? FileName { get; set; }
    }
    public class GetFileCommandHandler : IRequestHandler<GetFileCommand, IActionResult>
    {
        private readonly IFileManager _fileManager;

        public GetFileCommandHandler(IFileManager fileManager)
        {
            _fileManager = fileManager;
        }

        public async Task<IActionResult> Handle(GetFileCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileManager.GetFileAsync(request);
            return new OkObjectResult(result);
        }
    }
}