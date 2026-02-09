using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLayer
{
    public class User : IdentityUser
    {
        [NotMapped]
        [Required]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public override string? Email { get; set; }

        [MaxLength(30)]
        public string? Telephone { get; set; }
    }
}


