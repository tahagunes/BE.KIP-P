using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.FileTag
{
    public class GetFileTagCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? FileId { get; set; }
        public Guid? TagId { get; set; }
    }
    public class GetFileTagCommandHandler : IRequestHandler<GetFileTagCommand, IActionResult>
    {
        private readonly IFileTagManager _fileTagManager;

        public GetFileTagCommandHandler(IFileTagManager fileTagManager)
        {
            _fileTagManager = fileTagManager;
        }

        public async Task<IActionResult> Handle(GetFileTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileTagManager.GetFileTagsAsync(request);
            return new OkObjectResult(result);
        }
    }
}