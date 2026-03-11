using System.ComponentModel.DataAnnotations;
namespace Dormitory.Domain.Models
{
    public class Login
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
      
    }
}
