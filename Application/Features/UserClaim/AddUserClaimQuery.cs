using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.UserClaim
{
    public class AddUserClaimCommand : IRequest<IActionResult>
    {
        public required Guid UserId { get; set; }
        public required string ClaimType { get; set; }
        public required string ClaimValue { get; set; }
    }
    public class AddUserClaimCommandHandler : IRequestHandler<AddUserClaimCommand, IActionResult>
    {
        private readonly IUserClaimManager _userClaimManager;

        public AddUserClaimCommandHandler(IUserClaimManager userClaimManager)
        {
            _userClaimManager = userClaimManager;
        }

        public async Task<IActionResult> Handle(AddUserClaimCommand request, CancellationToken cancellationToken)
        {
            return await _userClaimManager.AddUserClaimAsync(request);
        }
    }
}