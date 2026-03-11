using System.ComponentModel.DataAnnotations;
namespace Dormitory.Domain.Models
{
    public class CreateRoleModel
    {
        [Required]
        public string RoleName { get; set; }
    }
}
