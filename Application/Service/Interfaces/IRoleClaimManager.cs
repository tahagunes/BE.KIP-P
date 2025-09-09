using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.RoleClaim;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IRoleClaimManager
    {
        Task<IActionResult> AddRoleClaimAsync(AddRoleClaimCommand request);
        Task<IActionResult> RemoveRoleClaimAsync(RemoveRoleClaimCommand request);
        Task<IActionResult> UpdateRoleClaimAsync(UpdateRoleClaimCommand request);

    }
}