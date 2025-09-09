using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Core.Entities;

namespace be.kip.Application.Service.Interfaces
{
    public interface IFileCourtFileRepository
    {
        Task AddFileCourtFileAsync(FileCourtFile request);
        IQueryable<FileCourtFile> GetAllFileCourtFilesAsync();
        Task DeleteFileCourtFileAsync(FileCourtFile fileCourtFile);
        Task<List<FileCourtFile>> AddFileCourtFilesAsync(List<FileCourtFile> fileCourtFiles);

    }
}