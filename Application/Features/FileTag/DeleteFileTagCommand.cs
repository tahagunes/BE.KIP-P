using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.FileTag
{
    public class DeleteFileTagCommand : IRequest<IActionResult>
    {
        public required Guid FileId { get; set; }
        public required Guid TagId { get; set; }
    }
    public class DeleteFileTagCommandHandler : IRequestHandler<DeleteFileTagCommand, IActionResult>
    {
        private readonly IFileTagManager _fileTagManager;

        public DeleteFileTagCommandHandler(IFileTagManager fileTagManager)
        {
            _fileTagManager = fileTagManager;
        }

        public async Task<IActionResult> Handle(DeleteFileTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileTagManager.DeleteFileTagAsync(request);
            return result;
        }
    }
}