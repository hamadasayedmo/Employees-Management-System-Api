using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace API_Implemantion.Models
{
    public class UserAccount : IdentityUser
    {

        [Required(ErrorMessage = "Full Name is required")]
        [MaxLength(100, ErrorMessage = "Full Name can't exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;


        [Required(ErrorMessage = "Birth Date is required")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }


        [Required(ErrorMessage = "Role is required")]
        [StringLength(20, ErrorMessage = "Role can't exceed 20 characters")]
        public string Role { get; set; } = "User";


        // Refresh Token 
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiration { get; set; }
    }
}
