using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.CourtFile;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface ICourtFileManager
    {
        Task<ActionResult> UploadCourtFileAsync(UploadCourtFileCommand request);
        Task<PaginatedResult<CourtFile>> GetCourtFileAsync(GetCourtFileCommand request);
        Task<ActionResult> DeleteCourtFileAsync(DeleteCourtFileCommand request);
    }
}