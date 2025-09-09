using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.DTOs.Tag;
using be.kip.Application.Features.Tag;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface ITagManager
    {
        Task<IActionResult> AddTagAsync(AddTagCommand request);
        Task<PaginatedResult<Tag>> GetTagsAsync(GetTagCommand request);
        Task<PaginatedResult<HierarchicalTagDto>> GetHierarchicalTagsAsync(GetTagCommand request);
        Task<List<Tag>> GetUpRelativeHierarchicalTagsAsync(Guid tagId);
        Task<IActionResult> DeleteTagAsync(DeleteTagCommand request);
        Task<IActionResult> UpdateTagAsync(UpdateTagCommand request);

    }
}