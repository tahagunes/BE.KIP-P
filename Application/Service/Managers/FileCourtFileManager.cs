using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileCourtFile;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Application.Service.Managers
{
    public class FileCourtFileManager : IFileCourtFileManager
    {
        private readonly IFileCourtFileRepository _fileCourtFileRepository;

        public FileCourtFileManager(IFileCourtFileRepository fileCourtFileRepository)
        {
            _fileCourtFileRepository = fileCourtFileRepository;
        }

        public Task<IActionResult> AddFileCourtFileAsync(AddFileCourtFileCommand request)
        {
            var existingFileCourtFile = _fileCourtFileRepository.GetAllFileCourtFilesAsync();
            if (existingFileCourtFile.Any(x => x.FileId == request.FileId && x.CourtId == request.CourtFileId))
            {
                return Task.FromResult<IActionResult>(new BadRequestObjectResult("File already associated with this court file."));
            }

            var fileCourtFile = new FileCourtFile
            {
                FileId = request.FileId,
                CourtId = request.CourtFileId
            };

            _fileCourtFileRepository.AddFileCourtFileAsync(fileCourtFile);
            return Task.FromResult<IActionResult>(new OkResult());
        }

        public Task<IActionResult> DeleteFileCourtFileAsync(DeleteFileCourtFileCommand request)
        {
            var fileCourtFile = _fileCourtFileRepository.GetAllFileCourtFilesAsync();
            var existingFileCourtFile = fileCourtFile.FirstOrDefault(x => x.FileId == request.FileId && x.CourtId == request.CourtFileId);
            if (existingFileCourtFile == null)
            {
                return Task.FromResult<IActionResult>(new NotFoundObjectResult("File court file not found."));
            }

            _fileCourtFileRepository.DeleteFileCourtFileAsync(existingFileCourtFile);
            return Task.FromResult<IActionResult>(new OkResult());
        }

        public async Task<PaginatedResult<FileCourtFile>> GetAllFileCourtFilesAsync(GetFileCourtFileCommand request)
        {
            var fileCourtFiles = _fileCourtFileRepository.GetAllFileCourtFilesAsync();

            if (request.FileId.HasValue)
            {
                fileCourtFiles = fileCourtFiles.Where(x => x.FileId == request.FileId.Value);
            }

            if (request.CourtFileId.HasValue)
            {
                fileCourtFiles = fileCourtFiles.Where(x => x.CourtId == request.CourtFileId.Value);
            }

            var totalCount = await fileCourtFiles.CountAsync();

            var items = await fileCourtFiles
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PaginatedResult<FileCourtFile>
            (
            items,
            totalCount,
            request.PageNumber,
            request.PageSize
            );

        }
    }
}