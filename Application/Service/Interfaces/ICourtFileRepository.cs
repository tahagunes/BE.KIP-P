using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface ICourtFileRepository
    {
        Task<ActionResult> AddCourtFilesAsync(List<CourtFile> courtFiles);
        IQueryable<CourtFile> GetAllCourtFiles();
        Task<ActionResult> DeleteCourtFileAsync(CourtFile courtFile);
        Task<CourtFile?> GetCourtFileByDecisionNoAsync(string decisionNo);
    }
}