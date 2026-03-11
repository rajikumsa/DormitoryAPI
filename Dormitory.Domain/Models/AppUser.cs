using Dormitory.Domain.Data;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Dormitory.Domain.Models
{
    public class AppUser : IdentityUser
    {

        [Required]
        public Enumirator.UserRole Role { get; set; }
       
    }
}
