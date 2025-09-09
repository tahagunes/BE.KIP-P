using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.File;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Entities;
using be.kip.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Infrastructure.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public FileRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ActionResult> AddFilesAsync(List<DecisionFile> request)
        {
            await _dbContext.DecisionFiles.AddRangeAsync(request);
            await _dbContext.SaveChangesAsync();
            return new OkObjectResult(request);
        }

        public async Task<ActionResult> DeleteFileAsync(DecisionFile file)
        {
            _dbContext.DecisionFiles.Remove(file);
            await _dbContext.SaveChangesAsync();
            return new OkResult();
        }

        public IQueryable<DecisionFile> GetAllFiles()
        {
            return _dbContext.DecisionFiles
                .Include(f => f.FileTags)
                .ThenInclude(ft => ft.Tag)
                .ThenInclude(f => f.Parent)
                .Include(f => f.FileCourtFiles)
                .ThenInclude(fc => fc.Court)
                .AsQueryable();
        }

        public async Task<DecisionFile?> GetFileByNameAsync(string fileName)
        {
            var file = await _dbContext.DecisionFiles
                .Include(f => f.FileTags)
                .ThenInclude(ft => ft.Tag)
                .ThenInclude(f => f.Parent)
                .FirstOrDefaultAsync(f => f.FileName == fileName);
            return file;
        }
    }
}