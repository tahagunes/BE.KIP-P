using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileTag;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IFileTagManager
    {
        Task<IActionResult> AddFileTagAsync(AddFileTagCommand request);
        Task<PaginatedResult<FileTag>> GetFileTagsAsync(GetFileTagCommand request);
        Task<IActionResult> DeleteFileTagAsync(DeleteFileTagCommand request);
    }
}