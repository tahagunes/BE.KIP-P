using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileCourtFile;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IFileCourtFileManager
    {
        Task<IActionResult> AddFileCourtFileAsync(AddFileCourtFileCommand request);
        Task<PaginatedResult<FileCourtFile>> GetAllFileCourtFilesAsync(GetFileCourtFileCommand request);
        Task<IActionResult> DeleteFileCourtFileAsync(DeleteFileCourtFileCommand request);
    }
}