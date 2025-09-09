using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.Tag
{
    public class AddTagCommand : IRequest<IActionResult>
    {
        public required string Name { get; set; }
        public required Guid? ParentId { get; set; }
    }
    public class AddTagCommandHandler : IRequestHandler<AddTagCommand, IActionResult>
    {
        private readonly ITagManager _tagManager;

        public AddTagCommandHandler(ITagManager tagManager)
        {
            _tagManager = tagManager;
        }

        public async Task<IActionResult> Handle(AddTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _tagManager.AddTagAsync(request);
            return result;
        }
    }
}