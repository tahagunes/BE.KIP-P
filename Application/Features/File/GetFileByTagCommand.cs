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
    public class GetFileByTagCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? TagId { get; set; }
    }
    public class GetFileByTagCommandHandler : IRequestHandler<GetFileByTagCommand, IActionResult>
    {
        private readonly IFileManager _fileManager;

        public GetFileByTagCommandHandler(IFileManager fileManager)
        {
            _fileManager = fileManager;
        }

        public async Task<IActionResult> Handle(GetFileByTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileManager.GetFilesByTagAsync(request);
            return new OkObjectResult(result);
        }
    }
}