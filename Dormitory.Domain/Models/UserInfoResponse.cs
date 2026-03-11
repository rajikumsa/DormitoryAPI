using Dormitory.Domain.Models;

namespace DormitoryAPI.DTOs.Account
{
    public class UserInfoResponse 
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsTwoFactorEnabled { get; set; }
    }
}
