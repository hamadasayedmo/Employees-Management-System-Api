using System.ComponentModel.DataAnnotations;

namespace API_Implemantion.DTOs
{
    public class AuthResponseDto
    {
        public bool IsAuthenticated { get; set; }  
        public string? Message { get; set; }      
        public string? Username { get; set; }     
        public string? Email { get; set; }        
        public string? Role { get; set; }         
        public string? RefreshToken { get; set; } 
        public string? Token { get; set; }        
        public DateTime? ExpiresOn { get; set; } 

    }
}
