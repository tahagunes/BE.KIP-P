using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Entities;
using be.kip.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace be.kip.Infrastructure.Repositories
{
    public class CourtFileRepository : ICourtFileRepository
    {
        public readonly ApplicationDbContext _context;

        public CourtFileRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ActionResult> AddCourtFilesAsync(List<CourtFile> courtFiles)
        {
            await _context.CourtFiles.AddRangeAsync(courtFiles);
            await _context.SaveChangesAsync();

            return new OkObjectResult(courtFiles);
        }

        public IQueryable<CourtFile> GetAllCourtFiles()
        {
            return _context.CourtFiles
                .AsQueryable();
        }

        public async Task<ActionResult> DeleteCourtFileAsync(CourtFile courtFile)
        {
            _context.CourtFiles.Remove(courtFile);
            await _context.SaveChangesAsync();
            return new OkResult();
        }

        public async Task<CourtFile?> GetCourtFileByDecisionNoAsync(string decisionNo)
        {
            var courtFile = await _context.CourtFiles.FirstOrDefaultAsync(cf => cf.DecisionNo == decisionNo);
            return courtFile;
        }
    }
}