using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.Tag
{
    public class DeleteTagCommand : IRequest<IActionResult>
    {
        public Guid Id { get; set; }
    }
    public class DeleteTagCommandHandler : IRequestHandler<DeleteTagCommand, IActionResult>
    {
        private readonly ITagManager _tagManager;

        public DeleteTagCommandHandler(ITagManager tagManager)
        {
            _tagManager = tagManager;
        }

        public async Task<IActionResult> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
        {
            return await _tagManager.DeleteTagAsync(request);
        }
    }
}