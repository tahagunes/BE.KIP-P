using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.File;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IFileManager
    {
        Task<ActionResult> UploadFileAsync(UploadFileCommand request);
        Task<PaginatedResult<DecisionFile>> GetFileAsync(GetFileCommand request);
        Task<ActionResult> DeleteFileAsync(DeleteFileCommand request);
        Task<PaginatedResult<DecisionFile>> GetFilesByTagAsync(GetFileByTagCommand request);
    }
}