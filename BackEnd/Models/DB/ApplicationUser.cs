using System;
using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Identity;

namespace Recepten.Models.DB
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [Required]
        [ProtectedPersonalData]
        public virtual string FirstName { get; set; }

        [Required]
        [ProtectedPersonalData]
        public virtual string LastName { get; set; }
    }
}