using System.ComponentModel.DataAnnotations;

namespace SalesERP.UI.Dtos.IdentityDto
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Kullanıcı adı boş geçilemez.")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Şifre boş geçilemez.")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
