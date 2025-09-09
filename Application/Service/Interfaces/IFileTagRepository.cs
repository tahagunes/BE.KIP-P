using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileTag;
using be.kip.Core.Common;
using be.kip.Core.Entities;

namespace be.kip.Application.Service.Interfaces
{
    public interface IFileTagRepository
    {
        Task AddFileTagAsync(FileTag request);
        IQueryable<FileTag> GetAllFileTagsAsync();
        Task<FileTag> GetFileTagByIdsAsync(DeleteFileTagCommand request);
        Task<List<FileTag?>> GetFileTagsByFileIdAsync(Guid request);
        Task DeleteFileTagAsync(FileTag request);
        Task DeleteFileTagMultipleAsync(List<FileTag> request);
    }
}