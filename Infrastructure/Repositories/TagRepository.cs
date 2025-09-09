using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Entities;
using be.kip.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Infrastructure.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly ApplicationDbContext _context;
        public TagRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> AddTagAsync(Tag request)
        {
            await _context.Tags.AddAsync(request);
            await _context.SaveChangesAsync();
            return new OkObjectResult(request);
        }

        public async Task<ActionResult> DeleteTagAsync(Tag request)
        {
            _context.Tags.Remove(request);
            await _context.SaveChangesAsync();
            return new OkResult();
        }

        public IQueryable<Tag> GetAllTags()
        {
            return _context.Tags.AsQueryable();
        }

        public Tag? GetTagByIdAsync(Guid id)
        {
            return _context.Tags.FirstOrDefault(t => t.Id == id);
        }

        public async Task<IActionResult> UpdateTagAsync(Tag request)
        {
            _context.Tags.Update(request);
            await _context.SaveChangesAsync();
            return new OkObjectResult(request);
        }
    }
}