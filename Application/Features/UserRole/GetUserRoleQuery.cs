using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.UserRole
{
    public class GetUserRoleCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? UserId { get; set; }
        public Guid? RoleId { get; set; }
        public string? UserName { get; set; }
        public string? RoleName { get; set; }
    }
    public class GetUserRoleCommandHandler : IRequestHandler<GetUserRoleCommand, IActionResult>
    {
        private readonly IUserRoleClaimManager _userRoleClaimManager;

        public GetUserRoleCommandHandler(IUserRoleClaimManager userRoleManager)
        {
            _userRoleClaimManager = userRoleManager;
        }

        public async Task<IActionResult> Handle(GetUserRoleCommand request, CancellationToken cancellationToken)
        {
            var result = await _userRoleClaimManager.GetAsync(request);
            return new OkObjectResult(result);
        }
    }
}