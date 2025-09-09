using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface ITagRepository
    {
        Task<IActionResult> AddTagAsync(Tag request);
        IQueryable<Tag> GetAllTags();
        Tag? GetTagByIdAsync(Guid id);
        Task<ActionResult> DeleteTagAsync(Tag request);
        Task<IActionResult> UpdateTagAsync(Tag request);
    }
}