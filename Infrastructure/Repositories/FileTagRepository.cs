using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileTag;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using be.kip.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Infrastructure.Repositories
{
    public class FileTagRepository : IFileTagRepository
    {
        private readonly ApplicationDbContext _context;
        public FileTagRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddFileTagAsync(FileTag request)
        {
            await _context.FileTags.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFileTagAsync(FileTag request)
        {
            _context.FileTags.Remove(request);
            await _context.SaveChangesAsync();
        }

        public Task DeleteFileTagMultipleAsync(List<FileTag> request)
        {
            _context.FileTags.RemoveRange(request);
            return _context.SaveChangesAsync();
        }

        public IQueryable<FileTag> GetAllFileTagsAsync()
        {
            return _context.FileTags
                .Include(ft => ft.Tag)
                .Include(ft => ft.File)
                .Select(ft => new FileTag
                {
                    Id = ft.Id,
                    FileId = ft.FileId,
                    TagId = ft.TagId,
                    File = ft.File,
                    Tag = ft.Tag
                }).AsQueryable();
        }

        public async Task<FileTag> GetFileTagByIdsAsync(DeleteFileTagCommand request)
        {
            var fileTag = await _context.FileTags
                .FirstOrDefaultAsync(ft => ft.FileId == request.FileId && ft.TagId == request.TagId);
            return fileTag!;
        }

        public async Task<List<FileTag?>> GetFileTagsByFileIdAsync(Guid request)
        {
            var fileTags = await _context.FileTags
                .Where(ft => ft.FileId == request)
                .ToListAsync();

            return fileTags;
        }
    }
}