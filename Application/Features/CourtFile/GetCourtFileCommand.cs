using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.CourtFile
{
    public class GetCourtFileCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? Id { get; set; }
    }

    public class GetCourtFileCommandHandler : IRequestHandler<GetCourtFileCommand, IActionResult>
    {
        private readonly ICourtFileManager _courtFileManager;

        public GetCourtFileCommandHandler(ICourtFileManager courtFileManager)
        {
            _courtFileManager = courtFileManager;
        }

        public async Task<IActionResult> Handle(GetCourtFileCommand request, CancellationToken cancellationToken)
        {
            var result = await _courtFileManager.GetCourtFileAsync(request);
            return new OkObjectResult(result);
        }
    }
}