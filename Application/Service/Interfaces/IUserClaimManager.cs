using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Features.RoleClaim;
using be.kip.Application.Features.UserClaim;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service.Interfaces
{
    public interface IUserClaimManager
    {
        Task<IActionResult> AddUserClaimAsync(AddUserClaimCommand request);
        Task<IActionResult> RemoveUserClaimAsync(RemoveUserClaimCommand request);
        Task<IActionResult> UpdateUserClaimAsync(UpdateUserClaimCommand request);
    }
}