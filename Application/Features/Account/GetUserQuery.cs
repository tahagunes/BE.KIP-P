using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.DTOs.Account;
using be.kip.Application.Service.Interfaces;
using be.kip.Core.Common;
using be.kip.Core.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.Account
{
    public class GetUserCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? Id { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }

    }
    public class GetUserCommandHandler : IRequestHandler<GetUserCommand, IActionResult>
    {
        private readonly IAccountManager _accountManager;
        public GetUserCommandHandler(IAccountManager accountManager)
        {
            _accountManager = accountManager;
        }
        public async Task<IActionResult> Handle(GetUserCommand request, CancellationToken cancellationToken)
        {
            var result = await _accountManager.GetAsync(request);
            return new OkObjectResult(result);
        }
    }
}