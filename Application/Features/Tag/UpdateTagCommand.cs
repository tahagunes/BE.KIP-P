using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.Tag
{
    public class UpdateTagCommand : IRequest<IActionResult>
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
    }

    public class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand, IActionResult>
    {
        private readonly ITagManager _tagManager;

        public UpdateTagCommandHandler(ITagManager tagManager)
        {
            _tagManager = tagManager;
        }

        public async Task<IActionResult> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _tagManager.UpdateTagAsync(request);
            return result;
        }
    }
}