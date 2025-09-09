using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Core.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace be.kip.Core.Entities
{
    public class AppUser : IdentityUser<Guid>, IAuditable
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }
}