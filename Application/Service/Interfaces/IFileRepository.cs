using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.File;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IFileRepository
    {
        Task<ActionResult> AddFilesAsync(List<DecisionFile> request);
        Task<DecisionFile?> GetFileByNameAsync(string fileName);
        IQueryable<DecisionFile> GetAllFiles();
        Task<ActionResult> DeleteFileAsync(DecisionFile file);

    }
}