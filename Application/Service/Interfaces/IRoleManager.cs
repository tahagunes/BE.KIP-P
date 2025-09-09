using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.DTOs.Role;
using be.kip.Application.Features.Account;
using be.kip.Application.Features.Role;
using be.kip.Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IRoleManager
    {
        Task<IActionResult> CreateAsync(CreateRoleCommand request);
        Task<IActionResult> UpdateAsync(UpdateRoleCommand request);
        Task<IActionResult> DeleteAsync(DeleteRoleCommand request);
        Task<PaginatedResult<GetRoleQueryResponse>> GetAsync(GetRoleCommand request);

    }
}