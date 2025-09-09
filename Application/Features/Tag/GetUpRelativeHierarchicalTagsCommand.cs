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
    public class GetUpRelativeHierarchicalTagsCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid FileId { get; set; }
    }
    public class GetUpRelativeHierarchicalTagsCommandHandler : IRequestHandler<GetUpRelativeHierarchicalTagsCommand, IActionResult>
    {
        private readonly ITagManager _tagManager;

        public GetUpRelativeHierarchicalTagsCommandHandler(ITagManager tagManager)
        {
            _tagManager = tagManager;
        }

        public async Task<IActionResult> Handle(GetUpRelativeHierarchicalTagsCommand request, CancellationToken cancellationToken)
        {
            var result = await _tagManager.GetUpRelativeHierarchicalTagsAsync(request.FileId);
            return new OkObjectResult(result);
        }
    }
}