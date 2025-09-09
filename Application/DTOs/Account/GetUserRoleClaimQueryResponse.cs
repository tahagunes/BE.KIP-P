using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace be.kip.Application.DTOs.Account
{
    public class GetUserRoleClaimQueryResponse
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
}