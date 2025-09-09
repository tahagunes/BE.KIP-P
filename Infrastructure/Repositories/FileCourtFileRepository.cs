using be.kip.Application.Service.Interfaces;
using be.kip.Core.Entities;
using be.kip.Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Infrastructure.Repositories
{
    public class FileCourtFileRepository : IFileCourtFileRepository
    {
        private readonly ApplicationDbContext _context;

        public FileCourtFileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddFileCourtFileAsync(FileCourtFile request)
        {
            await _context.FileCourtFiles.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public Task<List<FileCourtFile>> AddFileCourtFilesAsync(List<FileCourtFile> fileCourtFiles)
        {
            _context.FileCourtFiles.AddRange(fileCourtFiles);
            return _context.SaveChangesAsync().ContinueWith(t => fileCourtFiles);
        }

        public async Task DeleteFileCourtFileAsync(FileCourtFile fileCourtFile)
        {
            _context.FileCourtFiles.Remove(fileCourtFile);
            await _context.SaveChangesAsync();
        }

        public IQueryable<FileCourtFile> GetAllFileCourtFilesAsync()
        {
            return _context.FileCourtFiles.AsQueryable();
        }
    }
}