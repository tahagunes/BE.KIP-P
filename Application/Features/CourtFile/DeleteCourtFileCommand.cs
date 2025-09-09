using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.CourtFile
{
    public class DeleteCourtFileCommand : IRequest<IActionResult>
    {
        public Guid Id { get; set; }
    }

    public class DeleteCourtFileCommandHandler : IRequestHandler<DeleteCourtFileCommand, IActionResult>
    {
        private readonly ICourtFileManager _courtFileManager;

        public DeleteCourtFileCommandHandler(ICourtFileManager courtFileManager)
        {
            _courtFileManager = courtFileManager;
        }

        public async Task<IActionResult> Handle(DeleteCourtFileCommand request, CancellationToken cancellationToken)
        {
            return await _courtFileManager.DeleteCourtFileAsync(request);
        }
    }
}