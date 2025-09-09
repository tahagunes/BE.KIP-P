using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service
{
    public interface IRoleClaimRepository
    {
        Task<CustomRoleClaim> AddRoleClaimAsync(CustomRoleClaim roleClaim);
        Task<List<CustomRoleClaim>> GetRoleClaimByRoleIdAsync(Guid roleId);
        Task<CustomRoleClaim?> GetRoleClaimByIdAsync(Guid id);
        Task<IActionResult> RemoveRoleClaimAsync(CustomRoleClaim roleClaim);
        Task<IActionResult> UpdateRoleClaimAsync(CustomRoleClaim roleClaim);

    }
}