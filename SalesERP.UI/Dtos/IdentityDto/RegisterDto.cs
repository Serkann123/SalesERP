using System.ComponentModel.DataAnnotations;

namespace SalesERP.UI.Dtos.IdentityDto
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Ad alanı boş geçilemez.")]
        [MinLength(2, ErrorMessage = "Ad en az 2 karakter olmalıdır.")]
        [MaxLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Soyad alanı boş geçilemez.")]
        [MinLength(2, ErrorMessage = "Soyad en az 2 karakter olmalıdır.")]
        [MaxLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string? Surname { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı boş geçilemez.")]
        [MinLength(3, ErrorMessage = "Kullanıcı adı en az 3 karakter olmalıdır.")]
        [MaxLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir.")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Email alanı boş geçilemez.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir email adresi giriniz.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Şifre alanı boş bırakılamaz.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\!\?\*\.]).+$",
            ErrorMessage = "Şifre en az bir büyük harf, bir küçük harf, bir rakam ve bir özel karakter (!?*.) içermelidir.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [MaxLength(20, ErrorMessage = "Telefon numarası 20 karakteri geçemez.")]
        public string? PhoneNumber { get; set; }

        public bool Status { get; set; }
    }
}