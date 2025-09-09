using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.RoleClaim
{
    public class RemoveRoleClaimCommand : IRequest<IActionResult>
    {
        public Guid RoleId { get; set; }

    }
    public class RemoveRoleClaimCommandHandler : IRequestHandler<RemoveRoleClaimCommand, IActionResult>
    {
        private readonly IRoleClaimManager _roleClaimManager;

        public RemoveRoleClaimCommandHandler(IRoleClaimManager roleClaimManager)
        {
            _roleClaimManager = roleClaimManager;
        }
        public async Task<IActionResult> Handle(RemoveRoleClaimCommand request, CancellationToken cancellationToken)
        {
            return await _roleClaimManager.RemoveRoleClaimAsync(request);
        }
    }

}