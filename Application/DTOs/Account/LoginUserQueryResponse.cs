using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace be.kip.Application.DTOs.Account
{
    public class LoginUserQueryResponse
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}