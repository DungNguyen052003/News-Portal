using System.ComponentModel.DataAnnotations;

namespace PRN232_News_Project.DTOs
{
    public class GoogleAuthDTO
    {
        [Required(ErrorMessage = "Token không được để trống")]
        public string IdToken { get; set; } = null!;
    }

    public class GoogleUserInfo
    {
        public string Email { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string GivenName { get; set; } = null!;
        public string FamilyName { get; set; } = null!;
        public string Picture { get; set; } = null!;
    }
} 