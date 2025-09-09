using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.File;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace be.kip.Application.Service.Managers
{
    public class FileManager : IFileManager
    {
        // DecisionNo parçalayıcı
        public static (string year, string type, string count, int number) ParseDecisionNo(string decisionNo)
        {
            if (string.IsNullOrEmpty(decisionNo)) return ("", "", "", 0);
            var year = "";
            var type = "";
            var count = "";
            int number = 0;

            var dashSplit = decisionNo.Split('-');
            if (dashSplit.Length == 2)
            {
                int.TryParse(dashSplit[1], out number);
                var slashSplit = dashSplit[0].Split('/');
                if (slashSplit.Length == 2)
                {
                    year = slashSplit[0];
                    var dotSplit = slashSplit[1].Split('.');
                    if (dotSplit.Length == 2)
                    {
                        type = dotSplit[0];
                        count = dotSplit[1];
                    }
                    else
                    {
                        type = slashSplit[1];
                    }
                }
            }
            return (year, type, count, number);
        }
        private readonly IFileRepository _fileRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IFileTagRepository _fileTagRepository;
        private readonly IPdfReaderService _pdfReaderService;
        private readonly ILogger<FileManager> _logger;

        public FileManager(IFileRepository fileRepository, IPdfReaderService pdfReaderService, ILogger<FileManager> logger, ITagRepository tagRepository, IFileTagRepository fileTagRepository)
        {
            _fileTagRepository = fileTagRepository;
            _fileRepository = fileRepository;
            _pdfReaderService = pdfReaderService;
            _logger = logger;
            _tagRepository = tagRepository;
        }

        public Task<ActionResult> DeleteFileAsync(DeleteFileCommand request)
        {
            if (request.Id == Guid.Empty)
            {
                return Task.FromResult<ActionResult>(new BadRequestObjectResult("File ID is required"));
            }

            var file = _fileRepository.GetAllFiles().FirstOrDefault(x => x.Id == request.Id);
            if (file == null)
            {
                return Task.FromResult<ActionResult>(new NotFoundObjectResult("File not found"));
            }

            var filePath = Path.Combine("decisionfiles", file.Id.ToString() + Path.GetExtension(file.FileName));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return _fileRepository.DeleteFileAsync(file);
        }

        public async Task<PaginatedResult<DecisionFile>> GetFileAsync(GetFileCommand request)
        {
            var query = _fileRepository.GetAllFiles();
            query.OrderBy(x => x.FileName);
            if (request.Id.HasValue)
            {
                query = query.Where(x => x.Id == request.Id.Value);
            }
            if (!string.IsNullOrEmpty(request.FileName))
            {
                query = query.Where(x => x.FileName.ToLower().Contains(request.FileName.ToLower()));
            }
            // Sort by DecisionNo and DecisionDate in the database (string sort)
            if (request.IsDecsending)
            {
                query = query.OrderByDescending(x => x.DecisionDate)
                .ThenByDescending(x => x.DecisionNumber);

            }
            else
            {
                query = query.OrderBy(x => x.DecisionDate)
                .ThenBy(x => x.DecisionNumber);
            }
            var totalCount = await query.CountAsync();
            var items = await query.Skip((request.PageNumber - 1) * request.PageSize)
                                  .Take(request.PageSize)
                                  .ToListAsync();
            return await Task.FromResult(new PaginatedResult<DecisionFile>
            (
                items,
                totalCount,
                request.PageNumber,
                request.PageSize
            ));
        }

        public async Task<PaginatedResult<DecisionFile>> GetFilesByTagAsync(GetFileByTagCommand request)
        {
            // Get all file tags with the given TagId
            var fileTagsQuery = _fileTagRepository.GetAllFileTagsAsync()
                .Where(ft => ft.TagId == request.TagId)
                .Select(ft => ft.File);

            // Remove duplicates (in case a file has the tag multiple times)
            var filesQuery = fileTagsQuery.Distinct();

            if (request.IsDecsending)
            {
                filesQuery = filesQuery.OrderByDescending(x => x.DecisionDate)
                .ThenByDescending(x => x.DecisionNumber);
            }
            else
            {
                filesQuery = filesQuery.OrderBy(x => x.DecisionDate)
                .ThenBy(x => x.DecisionNumber);
            }


            var totalCount = await filesQuery.CountAsync();
            var items = await filesQuery.Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PaginatedResult<DecisionFile>(
                items,
                totalCount,
                request.PageNumber,
                request.PageSize
            );
        }

        public async Task<ActionResult> UploadFileAsync(UploadFileCommand request)
        {
            if (request == null || request.Files == null || request.Files.Count == 0)
            {
                return new BadRequestObjectResult("File is required");
            }

            var newFileEntities = new List<DecisionFile>();
            var newTags = new List<Tag>();
            var newFileTags = new List<FileTag>();
            var existingTags = await _tagRepository.GetAllTags().ToListAsync();

            foreach (var item in request.Files)
            {
                if (item.Length > 5 * 1024 * 1024) // 5 MB limit
                {
                    _logger.LogWarning("File {FileName} exceeds the size limit of 5 MB", item.FileName);
                    continue;
                }

                var fileId = Guid.NewGuid();
                var fileName = item.FileName;
                var fileExtension = Path.GetExtension(fileName);
                DateTime decisionDate = DateTime.MinValue;
                var decisionNo = "";
                var tenderer = "";
                var content = "";

                // Extract information from PDF if it's a PDF file
                if (fileExtension.ToLower() == ".pdf")
                {
                    try
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await item.CopyToAsync(memoryStream);
                            memoryStream.Position = 0;
                            var pdfInfo = await _pdfReaderService.ExtractDecisionInfoAsync(memoryStream);
                            if (pdfInfo != null)
                            {
                                // Convert string to DateTime
                                var dateStr = pdfInfo.DecisionDate;
                                if (!string.IsNullOrWhiteSpace(dateStr))
                                {
                                    string[] formats = { "dd.MM.yyyy", "dd/MM/yyyy", "MM/dd/yyyy" };
                                    foreach (var fmt in formats)
                                    {
                                        if (DateTime.TryParseExact(dateStr, fmt, null, System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var dt))
                                        {
                                            decisionDate = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                                            break;
                                        }
                                    }
                                    if (decisionDate == DateTime.MinValue && DateTime.TryParse(dateStr, out var dt2))
                                    {
                                        decisionDate = DateTime.SpecifyKind(dt2, DateTimeKind.Utc);
                                    }
                                }
                                decisionNo = pdfInfo.DecisionNo;
                                tenderer = pdfInfo.Tenderer;
                                content = pdfInfo.Content;
                            }
                        }
                        // DecisionNo parçalayıcı örnek kullanım
                        var parsedDecisionNo = ParseDecisionNo(decisionNo);
                        // parsedDecisionNo.year, parsedDecisionNo.type, parsedDecisionNo.subType, parsedDecisionNo.number kullanılabilir
                        var fileEntity = new DecisionFile
                        {
                            Id = fileId,
                            FileName = item.FileName,
                            FileType = item.ContentType,
                            DecisionYear = parsedDecisionNo.year,
                            DecisionType = parsedDecisionNo.type,
                            DecisionCount = parsedDecisionNo.count,
                            DecisionNumber = parsedDecisionNo.number,
                            DecisionDate = decisionDate,
                            Tenderer = tenderer,
                            Content = content
                            // İsterseniz DecisionFile'a yeni property ekleyip burada kullanabilirsiniz
                        };
                        newFileEntities.Add(fileEntity);

                        // Extract year from decision date for tagging
                        var fileYear = "";
                        if (decisionDate != DateTime.MinValue)
                        {
                            fileYear = decisionDate.Year.ToString();
                        }

                        var trimmedTenderer = tenderer?.Split(' ')[0].Trim();
                        var tendererCity = existingTags?.FirstOrDefault(x => x.Name.Equals(trimmedTenderer, StringComparison.OrdinalIgnoreCase));

                        if (tendererCity != null)
                        {
                            newFileTags?.Add(new FileTag
                            {
                                Id = Guid.NewGuid(),
                                FileId = fileEntity.Id,
                                TagId = tendererCity.Id
                            });
                            if (tendererCity.ParentId.HasValue)
                            {
                                newFileTags?.Add(new FileTag
                                {
                                    Id = Guid.NewGuid(),
                                    FileId = fileEntity.Id,
                                    TagId = tendererCity.ParentId.Value
                                });
                            }
                        }

                        // DecisionNoType tespiti ve tag eşlemesi daha okunabilir
                        var typeTagMap = new Dictionary<string, Guid>
                        {
                            { "UM", Guid.Parse("4b74e94a-3bf8-43a7-be2c-c8bf2b3f5369") }, // Mal Alım
                            { "UD", Guid.Parse("76e0d1b5-4fb1-4dc2-84c3-b3139b35c4ad") }, // Danışmanlık Hizmet
                            { "UH", Guid.Parse("e0950bb6-2e1b-41c9-bc21-476124356f84") }, // Hizmet Alım
                            { "UY", Guid.Parse("d4ec5fcf-e69f-4c92-9bf3-a9bfb73d096a") }  // Yapım İşi
                        };

                        string foundType = typeTagMap.Keys.FirstOrDefault(t => !string.IsNullOrEmpty(decisionNo) && decisionNo.Contains(t));
                        Tag fileType = null;
                        if (!string.IsNullOrEmpty(foundType) && typeTagMap.TryGetValue(foundType, out Guid tagId))
                        {
                            fileType = existingTags?.FirstOrDefault(x => x.Id == tagId);
                        }

                        if (fileType != null)
                        {
                            newFileTags?.Add(new FileTag
                            {
                                Id = Guid.NewGuid(),
                                FileId = fileEntity.Id,
                                TagId = fileType.Id
                            });
                            if (fileType.ParentId.HasValue)
                            {
                                newFileTags?.Add(new FileTag
                                {
                                    Id = Guid.NewGuid(),
                                    FileId = fileEntity.Id,
                                    TagId = fileType.ParentId.Value
                                });
                            }
                        }

                        if (!string.IsNullOrEmpty(fileYear))
                        {
                            var existingYearTag = existingTags?.FirstOrDefault(x => x.Name.Equals(fileYear, StringComparison.OrdinalIgnoreCase));
                            var alreadyAddedTag = newTags?.FirstOrDefault(x => x.Name.Equals(fileYear, StringComparison.OrdinalIgnoreCase));

                            if (existingYearTag != null)
                            {
                                // Tag already exists in database, just create file-tag relationship
                                newFileTags?.Add(new FileTag
                                {
                                    Id = Guid.NewGuid(),
                                    FileId = fileEntity.Id,
                                    TagId = existingYearTag.Id
                                });
                                if (existingYearTag.ParentId.HasValue)
                                {
                                    newFileTags?.Add(new FileTag
                                    {
                                        Id = Guid.NewGuid(),
                                        FileId = fileEntity.Id,
                                        TagId = existingYearTag.ParentId.Value
                                    });
                                }
                            }
                            else if (alreadyAddedTag != null)
                            {
                                // Tag is being created in this batch, create file-tag relationship with the new tag
                                newFileTags?.Add(new FileTag
                                {
                                    Id = Guid.NewGuid(),
                                    FileId = fileEntity.Id,
                                    TagId = alreadyAddedTag.Id
                                });
                                if (alreadyAddedTag.ParentId.HasValue)
                                {
                                    newFileTags?.Add(new FileTag
                                    {
                                        Id = Guid.NewGuid(),
                                        FileId = fileEntity.Id,
                                        TagId = alreadyAddedTag.ParentId.Value
                                    });
                                }
                            }
                            else
                            {
                                // Tag doesn't exist, create new tag and file-tag relationship
                                var parentTag = existingTags?.FirstOrDefault(x => x.Name.Equals("YILLAR", StringComparison.OrdinalIgnoreCase));
                                var newYearTag = new Tag
                                {
                                    Id = Guid.NewGuid(),
                                    Name = fileYear,
                                    ParentId = parentTag?.Id
                                };
                                newTags?.Add(newYearTag);
                                newFileTags?.Add(new FileTag
                                {
                                    Id = Guid.NewGuid(),
                                    FileId = fileEntity.Id,
                                    TagId = newYearTag.Id
                                });
                                if (newYearTag.ParentId.HasValue)
                                {
                                    newFileTags?.Add(new FileTag
                                    {
                                        Id = Guid.NewGuid(),
                                        FileId = fileEntity.Id,
                                        TagId = newYearTag.ParentId.Value
                                    });
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error extracting PDF information from file: {FileName}", fileName);
                        continue;
                    }
                }
            }

            if (newFileEntities.Count == 0)
            {
                return new BadRequestObjectResult("No valid files to upload");
            }

            await _fileRepository.AddFilesAsync(newFileEntities);


            // Add new tags to database
            if (newTags != null)
            {
                foreach (var tag in newTags)
                {
                    await _tagRepository.AddTagAsync(tag);
                }
            }

            // Add file-tag relationships
            if (newFileTags != null)
            {
                foreach (var fileTag in newFileTags)
                {
                    await _fileTagRepository.AddFileTagAsync(fileTag);
                }
            }

            return new OkObjectResult(newFileEntities);

        }

    }
}