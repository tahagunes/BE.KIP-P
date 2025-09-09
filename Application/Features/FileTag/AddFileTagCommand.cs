using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.FileTag
{
    public class AddFileTagCommand : IRequest<IActionResult>
    {
        public required Guid FileId { get; set; }
        public required Guid TagId { get; set; }
    }
    public class AddFileTagCommandHandler : IRequestHandler<AddFileTagCommand, IActionResult>
    {
        private readonly IFileTagManager _fileTagManager;

        public AddFileTagCommandHandler(IFileTagManager fileTagManager)
        {
            _fileTagManager = fileTagManager;
        }

        public async Task<IActionResult> Handle(AddFileTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _fileTagManager.AddFileTagAsync(request);
            return result;
        }
    }
}