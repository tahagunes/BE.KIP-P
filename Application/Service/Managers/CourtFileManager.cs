using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.CourtFile;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Application.Service.Managers
{
    public class CourtFileManager : ICourtFileManager
    {
        private readonly ICourtFileRepository _courtFileRepository;
        private readonly IFileCourtFileRepository _fileCourtFileRepository;
        private readonly IFileRepository _fileRepository;
        private readonly IPdfReaderService _pdfReaderService;
        private readonly ILogger<CourtFileManager> _logger;

        public CourtFileManager(ICourtFileRepository courtFileRepository, IPdfReaderService pdfReaderService, ILogger<CourtFileManager> logger, IFileRepository fileRepository, IFileCourtFileRepository fileCourtFileRepository)
        {
            _fileRepository = fileRepository;
            _courtFileRepository = courtFileRepository;
            _pdfReaderService = pdfReaderService;
            _logger = logger;
            _fileCourtFileRepository = fileCourtFileRepository;
        }
        public Task<ActionResult> DeleteCourtFileAsync(DeleteCourtFileCommand request)
        {
            var courtFile = _courtFileRepository.GetAllCourtFiles()
                .FirstOrDefault(cf => cf.Id == request.Id);

            if (courtFile == null)
            {
                return Task.FromResult<ActionResult>(new NotFoundResult());
            }

            return _courtFileRepository.DeleteCourtFileAsync(courtFile);
        }

        public async Task<PaginatedResult<CourtFile>> GetCourtFileAsync(GetCourtFileCommand request)
        {
            var query = _courtFileRepository.GetAllCourtFiles();

            if (request.Id.HasValue)
            {
                query = query.Where(cf => cf.Id == request.Id.Value);
            }
            if (request.IsDecsending)
            {
                query = query.OrderByDescending(cf => cf.CreatedAt);
            }
            else
            {
                query = query.OrderBy(cf => cf.CreatedAt);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((request.PageNumber - 1) * request.PageSize)
                            .Take(request.PageSize)
                            .ToListAsync();

            return await Task.FromResult(new PaginatedResult<CourtFile>
            (
                items,
                totalCount,
                request.PageNumber,
                request.PageSize
            ));
        }

        public async Task<ActionResult> UploadCourtFileAsync(UploadCourtFileCommand request)
        {
            if (request.Files == null || !request.Files.Any())
            {
                return new BadRequestObjectResult("No files provided.");
            }

            var courtFiles = new List<CourtFile>();
            var newFileCourtFiles = new List<FileCourtFile>();

            foreach (var file in request.Files)
            {
                if (file.Length > 5 * 1024 * 1024) // 5 MB limit
                {
                    _logger.LogWarning("File {FileName} exceeds the size limit of 5 MB.", file.FileName);
                    continue;
                }


                var fileId = Guid.NewGuid();
                var fileName = file.FileName;
                var fileExtension = Path.GetExtension(fileName);
                var courtDate = "";
                var decisionNo = "";
                var content = "";

                if (fileExtension.ToLower() == ".pdf")
                {
                    try
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await file.CopyToAsync(memoryStream);
                            memoryStream.Position = 0;
                            var pdfInfo = await _pdfReaderService.ExtractDecisionInfoAsync(memoryStream);
                            if (pdfInfo != null)
                            {
                                courtDate = pdfInfo.CourtDate;
                                decisionNo = pdfInfo.DecisionNo;
                                content = pdfInfo.Content;
                            }
                        }
                        var existingCourtFile = await _courtFileRepository.GetCourtFileByDecisionNoAsync(decisionNo);
                        if (existingCourtFile is null)
                        {
                            var courtFile = new CourtFile
                            {
                                Id = fileId,
                                FileName = fileName,
                                FileType = fileExtension,
                                CourtDate = courtDate,
                                DecisionNo = decisionNo,
                                Content = content,
                            };
                            courtFiles.Add(courtFile);

                            var allFiles = _fileRepository.GetAllFiles();
                            // DecisionNo'yu parçalayıp birleştirerek ve null kontrolüyle eşleşme
                            var matchedFile = allFiles.FirstOrDefault(f =>
                                !string.IsNullOrEmpty((f.DecisionYear) + "/" + (f.DecisionType) + "." + (f.DecisionCount) + "-" + (f.DecisionNumber)) &&
                                System.Text.RegularExpressions.Regex.IsMatch(content, $@"\b{System.Text.RegularExpressions.Regex.Escape((f.DecisionYear) + "/" + (f.DecisionType) + "." + (f.DecisionCount) + "-" + (f.DecisionNumber))}\b")
                            );
                            if (matchedFile is not null)
                            {
                                var fileCourtFile = new FileCourtFile
                                {
                                    Id = Guid.NewGuid(),
                                    FileId = matchedFile.Id,
                                    CourtId = courtFile.Id
                                };
                                newFileCourtFiles.Add(fileCourtFile);
                            }
                            else
                            {
                                courtFiles.Remove(courtFile);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error extracting PDF information from file: {FileName}", fileName);
                    }
                }

            }

            if (courtFiles.Count == 0)
            {
                return new BadRequestObjectResult("No new files to upload.");
            }

            if (newFileCourtFiles.Count == 0)
            {
                return new OkObjectResult("Files uploaded successfully, but no matching files found.");
            }

            if (courtFiles.Count > 0)
            {
                var result = await _courtFileRepository.AddCourtFilesAsync(courtFiles);
            }

            if (newFileCourtFiles.Count > 0)
            {
                var fileCourtFileResults = await _fileCourtFileRepository.AddFileCourtFilesAsync(newFileCourtFiles);
            }

            return new OkObjectResult(newFileCourtFiles);
        }
    }
}