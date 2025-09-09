using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.DTOs.Account;
using be.kip.Application.Features;
using be.kip.Application.Features.Account;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using static be.kip.Application.Features.Account.GetRefreshTokenQuery;

namespace be.kip.Application.Service.Interfaces
{
    public interface IAccountManager
    {
        Task<ActionResult> CreateAsync(CreateUserCommand model);
        Task<ActionResult> Login(LoginCommand model);
        Task<PaginatedResult<GetUserQueryResponse>> GetAsync(GetUserCommand request);
        Task<IActionResult> RefreshTokenAsync(RefreshTokenCommand request);
        Task<IActionResult> UpdateAsync(UpdateUserCommand request);
        Task<IActionResult> DeleteAsync(DeleteUserCommand request);
    }
}