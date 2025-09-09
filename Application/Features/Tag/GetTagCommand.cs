using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.Tag
{
    public class GetTagCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
    }
    public class GetTagCommandHandler : IRequestHandler<GetTagCommand, IActionResult>
    {
        private readonly ITagManager _tagManager;

        public GetTagCommandHandler(ITagManager tagManager)
        {
            _tagManager = tagManager;
        }

        public async Task<IActionResult> Handle(GetTagCommand request, CancellationToken cancellationToken)
        {
            var result = await _tagManager.GetTagsAsync(request);
            return new OkObjectResult(result);
        }
    }
}