using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.DTOs.Tag;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.Tag
{
    public class GetHierarchicalTagCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
    }

    public class GetHierarchicalTagCommandHandler : IRequestHandler<GetHierarchicalTagCommand, IActionResult>
    {
        private readonly ITagManager _tagManager;

        public GetHierarchicalTagCommandHandler(ITagManager tagManager)
        {
            _tagManager = tagManager;
        }

        public async Task<IActionResult> Handle(GetHierarchicalTagCommand request, CancellationToken cancellationToken)
        {
            var getTagCommand = new GetTagCommand
            {
                Id = request.Id,
                Name = request.Name,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                IsDecsending = request.IsDecsending
            };

            var result = await _tagManager.GetHierarchicalTagsAsync(getTagCommand);
            return new OkObjectResult(result);
        }
    }
}
