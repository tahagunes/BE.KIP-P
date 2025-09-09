using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.DTOs.Account;
using be.kip.Application.Features.UserRole;
using be.kip.Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IUserRoleClaimManager
    {
        Task<IActionResult> AddUserRoleAsync(AddUserRoleCommand request);
        Task<PaginatedResult<GetUserRoleClaimQueryResponse>> GetAsync(GetUserRoleCommand request);
        Task<IActionResult> RemoveUserRoleAsync(RemoveUserRoleCommand request);
    }
}