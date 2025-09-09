using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace be.kip.Application.DTOs.Account
{
    public class GetUserQueryResponse
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}