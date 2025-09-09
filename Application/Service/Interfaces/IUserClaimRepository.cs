using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Service
{
    public interface IUserClaimRepository
    {
        Task<CustomUserClaim> AddUserClaimAsync(CustomUserClaim userClaim);
        Task<List<CustomUserClaim>> GetUserClaimByUserIdAsync(Guid userId);
        Task<CustomUserClaim?> GetUserClaimByIdAsync(Guid id);
        Task<IActionResult> RemoveUserClaimAsync(CustomUserClaim userClaim);
        Task<IActionResult> UpdateUserClaimAsync(CustomUserClaim userClaim);
    }
}