using System.ComponentModel.DataAnnotations;
namespace Dormitory.Domain.Models
{
    public class AddToRoleModel
    {
        [Required]
        public string UserId { get; set; }
        [Required]
        public string Role { get; set; }
    }
}
