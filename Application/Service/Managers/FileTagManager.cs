using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.FileTag;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Application.Service.Managers
{
    public class FileTagManager : IFileTagManager
    {
        private readonly IFileTagRepository _fileTagRepository;
        private readonly ITagRepository _tagRepository;

        public FileTagManager(IFileTagRepository fileTagRepository, ITagRepository tagRepository)
        {
            _fileTagRepository = fileTagRepository;
            _tagRepository = tagRepository;
        }
        public async Task<IActionResult> AddFileTagAsync(AddFileTagCommand request)
        {
            // Get all tags to work with the hierarchy
            var allTags = await _tagRepository.GetAllTags()
                .Include(t => t.Parent)
                .Include(t => t.Children)
                .ToListAsync();

            // Get the target tag (the one we want to add)
            var targetTag = allTags.FirstOrDefault(t => t.Id == request.TagId);
            if (targetTag == null)
            {
                return new BadRequestObjectResult("Tag not found");
            }

            // Get all parent tags that need to be added
            var tagsToAdd = new List<Guid>();
            var currentTag = targetTag;

            // Add the target tag first
            tagsToAdd.Add(currentTag.Id);

            // Traverse up to get all parent tags
            while (currentTag.ParentId.HasValue)
            {
                var parent = allTags.FirstOrDefault(t => t.Id == currentTag.ParentId.Value);
                if (parent == null)
                {
                    break;
                }
                tagsToAdd.Add(parent.Id);
                currentTag = parent;
            }

            // Get existing file tags for this file
            var existingFileTags = await _fileTagRepository.GetAllFileTagsAsync()
                .Where(ft => ft.FileId == request.FileId)
                .ToListAsync();

            var existingTagIds = existingFileTags.Select(ft => ft.TagId).ToList();

            // Add only the tags that don't already exist
            foreach (var tagId in tagsToAdd)
            {
                if (!existingTagIds.Contains(tagId))
                {
                    await _fileTagRepository.AddFileTagAsync(new FileTag
                    {
                        Id = Guid.NewGuid(),
                        FileId = request.FileId,
                        TagId = tagId
                    });
                }
            }

            return new OkResult();
        }

        public async Task<IActionResult> DeleteFileTagAsync(DeleteFileTagCommand request)
        {
            // First, try to find the direct file tag
            var fileTag = await _fileTagRepository.GetFileTagByIdsAsync(request);

            // If direct file tag doesn't exist, check if this tag is a parent of existing file tags
            if (fileTag == null)
            {
                // Get all file tags for the specified file
                var fileTagsForFile = await _fileTagRepository.GetAllFileTagsAsync()
                    .Where(ft => ft.FileId == request.FileId)
                    .ToListAsync();

                if (!fileTagsForFile.Any())
                {
                    return new NotFoundResult();
                }

                // Get all tags to check hierarchy
                var allTags = await _tagRepository.GetAllTags()
                    .Include(t => t.Parent)
                    .Include(t => t.Children)
                    .ToListAsync();

                var deletingTag = allTags.FirstOrDefault(t => t.Id == request.TagId);
                if (deletingTag == null)
                {
                    return new NotFoundResult();
                }

                // Find all file tags that are children of the tag we want to delete
                var childFileTagsToDelete = new List<FileTag>();

                foreach (var existingFileTag in fileTagsForFile)
                {
                    var existingTag = allTags.FirstOrDefault(t => t.Id == existingFileTag.TagId);
                    if (existingTag != null && IsParentOf(deletingTag, existingTag, allTags))
                    {
                        childFileTagsToDelete.Add(existingFileTag);
                    }
                }

                // If no children found, the tag is not related to this file
                if (!childFileTagsToDelete.Any())
                {
                    return new NotFoundResult();
                }

                // Delete all child file tags
                foreach (var childFileTag in childFileTagsToDelete)
                {
                    await _fileTagRepository.DeleteFileTagAsync(childFileTag);
                }

                return new OkResult();
            }

            // If direct file tag exists, handle normal deletion with cascade
            var tagToDelete = fileTag.TagId;

            // Get all tags associated with the same file (excluding the one being deleted)
            var allFileTagsForFile = await _fileTagRepository.GetAllFileTagsAsync()
                .Where(ft => ft.FileId == fileTag.FileId && ft.TagId != tagToDelete)
                .ToListAsync();

            if (allFileTagsForFile.Any())
            {
                // Get all tags to check hierarchy
                var allTagsForHierarchy = await _tagRepository.GetAllTags()
                    .Include(t => t.Parent)
                    .Include(t => t.Children)
                    .ToListAsync();

                var deletingTagForCascade = allTagsForHierarchy.FirstOrDefault(t => t.Id == tagToDelete);
                if (deletingTagForCascade != null)
                {
                    // Check if any remaining file tags are children of the tag being deleted
                    var childFileTagsToDeleteForCascade = new List<FileTag>();

                    foreach (var remainingFileTag in allFileTagsForFile)
                    {
                        var remainingTag = allTagsForHierarchy.FirstOrDefault(t => t.Id == remainingFileTag.TagId);
                        if (remainingTag != null && IsParentOf(deletingTagForCascade, remainingTag, allTagsForHierarchy))
                        {
                            childFileTagsToDeleteForCascade.Add(remainingFileTag);
                        }
                    }

                    // Delete child file tags first
                    foreach (var childFileTag in childFileTagsToDeleteForCascade)
                    {
                        await _fileTagRepository.DeleteFileTagAsync(childFileTag);
                    }
                }
            }

            // Delete the main file tag
            await _fileTagRepository.DeleteFileTagAsync(fileTag);
            return new OkResult();
        }

        public async Task<PaginatedResult<FileTag>> GetFileTagsAsync(GetFileTagCommand request)
        {
            var query = _fileTagRepository.GetAllFileTagsAsync();

            if (request.FileId.HasValue)
            {
                query = query.Where(ft => ft.FileId == request.FileId.Value);
            }

            if (request.TagId.HasValue)
            {
                // Get all tags to work with the hierarchy
                var allTags = await _tagRepository.GetAllTags()
                    .Include(t => t.Parent)
                    .Include(t => t.Children)
                    .ToListAsync();

                var targetTag = allTags.FirstOrDefault(t => t.Id == request.TagId.Value);
                if (targetTag != null)
                {
                    // Get all descendant tag IDs (including the parent tag itself)
                    var descendantTagIds = new List<Guid> { request.TagId.Value };
                    descendantTagIds.AddRange(GetChildTagIds(targetTag, allTags));

                    // Filter files that have any of these tag IDs
                    query = query.Where(ft => descendantTagIds.Contains(ft.TagId));
                }
                else
                {
                    // If tag not found, just search for the exact tag ID
                    query = query.Where(ft => ft.TagId == request.TagId.Value);
                }
            }

            // Group by FileId to eliminate duplicate files and get distinct file tags
            var distinctQuery = query.GroupBy(ft => ft.FileId).Select(g => g.First());

            var totalCount = await distinctQuery.CountAsync();

            var items = await distinctQuery
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PaginatedResult<FileTag>
             (items,
               totalCount,
                request.PageNumber,
                request.PageSize
                );
        }

        private bool IsParentOf(Tag potentialParent, Tag childTag, List<Tag> allTags)
        {
            var currentTag = childTag;
            while (currentTag.ParentId.HasValue)
            {
                if (currentTag.ParentId.Value == potentialParent.Id)
                {
                    return true;
                }
                currentTag = allTags.FirstOrDefault(t => t.Id == currentTag.ParentId.Value);
                if (currentTag == null) break;
            }
            return false;
        }

        private List<Guid> GetChildTagIds(Tag tag, List<Tag> allTags)
        {
            var childIds = new List<Guid>();
            var directChildren = allTags.Where(t => t.ParentId == tag.Id).ToList();

            foreach (var child in directChildren)
            {
                childIds.Add(child.Id);
                // Recursively get all descendants
                childIds.AddRange(GetChildTagIds(child, allTags));
            }

            return childIds;
        }
    }
}