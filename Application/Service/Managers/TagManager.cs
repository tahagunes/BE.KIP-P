using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.DTOs.Tag;
using be.kip.Application.Features.Tag;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Application.Service.Managers
{
    public class TagManager : ITagManager
    {
        private readonly ITagRepository _tagRepository;
        private readonly IFileTagRepository _fileTagRepository;
        public TagManager(ITagRepository tagRepository, IFileTagRepository fileTagRepository)
        {
            _tagRepository = tagRepository;
            _fileTagRepository = fileTagRepository;
        }
        public async Task<IActionResult> AddTagAsync([FromBody] AddTagCommand request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return new BadRequestObjectResult("Tag name cannot be empty");
            }

            var tag = new Core.Entities.Tag
            {
                Name = request.Name,
                ParentId = request.ParentId
            };

            return await _tagRepository.AddTagAsync(tag);
        }

        public async Task<IActionResult> DeleteTagAsync(DeleteTagCommand request)
        {
            if (request.Id == Guid.Empty)
            {
                return new BadRequestObjectResult("Tag ID cannot be empty");
            }

            var tag = _tagRepository.GetTagByIdAsync(request.Id);
            if (tag == null)
            {
                return new NotFoundObjectResult("Tag not found");
            }
            var children = await _tagRepository.GetAllTags()
                .Where(t => t.ParentId == request.Id)
                .ToListAsync();

            if (children.Any())
            {
                return new BadRequestObjectResult("Cannot delete tag with child tags. Please delete child tags first.");
            }

            // Check if tag has any associated file tags and delete them first
            var associatedFileTags = await _fileTagRepository.GetAllFileTagsAsync()
                .Where(ft => ft.TagId == request.Id)
                .ToListAsync();

            await _fileTagRepository.DeleteFileTagMultipleAsync(associatedFileTags);

            await _tagRepository.DeleteTagAsync(tag);
            return new OkObjectResult("Tag and associated file tags deleted successfully");
        }

        public async Task<PaginatedResult<Tag>> GetTagsAsync(GetTagCommand request)
        {
            IQueryable<Tag> tags = _tagRepository.GetAllTags()
                .Include(t => t.Parent)
                .Include(t => t.Children);

            if (request.Id.HasValue)
            {
                tags = tags.Where(t => t.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                tags = tags.Where(t => t.Name.ToLower().Contains(request.Name.ToLower()));
            }

            if (request.IsDecsending)
            {
                tags = tags.OrderByDescending(t => t.Name);
            }
            else
            {
                tags = tags.OrderBy(t => t.Name);
            }
            var totalCount = await tags.CountAsync();

            var paginatedTags = await tags
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return await Task.FromResult(new PaginatedResult<Tag>
            (
                paginatedTags,
                totalCount,
                request.PageNumber,
                request.PageSize
            ));
        }

        public async Task<PaginatedResult<HierarchicalTagDto>> GetHierarchicalTagsAsync(GetTagCommand request)
        {
            IQueryable<Tag> tags = _tagRepository.GetAllTags()
                .Include(t => t.Parent)
                .Include(t => t.Children);

            // Apply filters
            if (request.Id.HasValue)
            {
                tags = tags.Where(t => t.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                tags = tags.Where(t => t.Name.ToLower().Contains(request.Name.ToLower()));
            }

            // Get all matching tags
            var allTags = await tags.ToListAsync();

            // Get root tags (tags without parents) and build hierarchy
            var rootTags = allTags.Where(t => t.ParentId == null).OrderBy(t => t.Name).ToList();

            // Build hierarchical structure
            var hierarchicalTags = rootTags.Select(tag => BuildHierarchicalTag(tag, allTags)).ToList();

            // Apply sorting
            if (request.IsDecsending)
            {
                hierarchicalTags = hierarchicalTags.OrderByDescending(t => t.Name).ToList();
                SortChildrenDescending(hierarchicalTags);
            }
            else
            {
                hierarchicalTags = hierarchicalTags.OrderBy(t => t.Name).ToList();
                SortChildrenAscending(hierarchicalTags);
            }

            // Apply pagination to root level tags only
            var totalCount = hierarchicalTags.Count;
            var paginatedHierarchicalTags = hierarchicalTags
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<HierarchicalTagDto>
            (
                paginatedHierarchicalTags,
                totalCount,
                request.PageNumber,
                request.PageSize
            );
        }

        private HierarchicalTagDto BuildHierarchicalTag(Tag tag, List<Tag> allTags)
        {
            var hierarchicalTag = new HierarchicalTagDto
            {
                Id = tag.Id,
                Name = tag.Name,
                ParentId = tag.ParentId,
                CreatedAt = tag.CreatedAt,
                UpdatedAt = tag.UpdatedAt,
                Children = new List<HierarchicalTagDto>()
            };

            // Find and add children recursively
            var children = allTags.Where(t => t.ParentId == tag.Id).OrderBy(t => t.Name).ToList();
            foreach (var child in children)
            {
                hierarchicalTag.Children.Add(BuildHierarchicalTag(child, allTags));
            }

            return hierarchicalTag;
        }

        private void SortChildrenAscending(List<HierarchicalTagDto> tags)
        {
            foreach (var tag in tags)
            {
                tag.Children = tag.Children.OrderBy(c => c.Name).ToList();
                SortChildrenAscending(tag.Children);
            }
        }

        private void SortChildrenDescending(List<HierarchicalTagDto> tags)
        {
            foreach (var tag in tags)
            {
                tag.Children = tag.Children.OrderByDescending(c => c.Name).ToList();
                SortChildrenDescending(tag.Children);
            }
        }

        public async Task<List<Tag>> GetUpRelativeHierarchicalTagsAsync(Guid FileId)
        {
            // Get all tags associated with the file
            var fileTags = await _fileTagRepository.GetAllFileTagsAsync()
                .Where(ft => ft.FileId == FileId)
                .Select(ft => new Tag
                {
                    Id = ft.Tag.Id,
                    Name = ft.Tag.Name,
                    ParentId = ft.Tag.ParentId,
                    CreatedAt = ft.Tag.CreatedAt,
                    UpdatedAt = ft.Tag.UpdatedAt,
                    Children = new List<Tag>() // Empty children list
                })
                .Distinct()
                .ToListAsync();

            // Build the hierarchy efficiently using dictionary lookup O(n)
            var tagDictionary = fileTags.ToDictionary(t => t.Id, t => t);
            var rootTags = new List<Tag>();

            foreach (var tag in fileTags)
            {
                if (tag.ParentId.HasValue && tagDictionary.ContainsKey(tag.ParentId.Value))
                {
                    // Tag has a parent in the collection - add it as a child
                    var parentTag = tagDictionary[tag.ParentId.Value];
                    if (parentTag.Children == null)
                    {
                        parentTag.Children = new List<Tag>();
                    }
                    parentTag.Children.Add(tag);
                }
                else
                {
                    // Tag has no parent or parent not in collection - it's a root tag
                    rootTags.Add(tag);
                }
            }

            fileTags = rootTags;
            return fileTags;
        }

        public Task<IActionResult> UpdateTagAsync(UpdateTagCommand request)
        {
            if (request.Id == Guid.Empty)
            {
                return Task.FromResult<IActionResult>(new BadRequestObjectResult("Tag ID cannot be empty"));
            }

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Task.FromResult<IActionResult>(new BadRequestObjectResult("Tag name cannot be empty"));
            }

            var tag = _tagRepository.GetTagByIdAsync(request.Id);
            if (tag == null)
            {
                return Task.FromResult<IActionResult>(new NotFoundObjectResult("Tag not found"));
            }

            tag.Name = request.Name;

            return _tagRepository.UpdateTagAsync(tag);
        }

    }
}