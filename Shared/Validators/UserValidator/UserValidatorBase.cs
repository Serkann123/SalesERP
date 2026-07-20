using FluentValidation;
using Microsoft.AspNetCore.Http;
using SalesERP.Shared.Utilities;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.UserValidator;

public abstract class UserValidatorBase<T> : AbstractValidator<T>
{
    protected void AddCommonRules(
        Expression<Func<T, string?>> name,
        Expression<Func<T, string?>> surname,
        Expression<Func<T, string?>> userName,
        Expression<Func<T, string?>> roleName,
        Expression<Func<T, string?>> email,
        Expression<Func<T, string?>> phone)
    {
        RuleFor(name)
            .NotEmpty().WithMessage("Ad alanı zorunludur.")
            .MinimumLength(3).WithMessage("Ad en az 3 karakter olmalıdır.")
            .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.")
            .NoHtml("Ad HTML etiketi içeremez.");

        RuleFor(surname)
            .NotEmpty().WithMessage("Soyad alanı zorunludur.")
            .MinimumLength(3).WithMessage("Soyad en az 3 karakter olmalıdır.")
            .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.")
            .NoHtml("Soyad HTML etiketi içeremez.");

        RuleFor(userName)
            .NotEmpty().WithMessage("Kullanıcı adı zorunludur.")
            .MinimumLength(3).WithMessage("Kullanıcı adı en az 3 karakter olmalıdır.")
            .MaximumLength(30).WithMessage("Kullanıcı adı en fazla 30 karakter olabilir.")
            .NoHtml("Kullanıcı adı HTML etiketi içeremez.");

        RuleFor(roleName)
            .NotEmpty().WithMessage("Rol seçimi zorunludur.")
            .NoHtml("Rol adı HTML etiketi içeremez.");

        RuleFor(email)
            .NotEmpty().WithMessage("E-posta alanı zorunludur.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
            .MaximumLength(256).WithMessage("E-posta en fazla 256 karakter olabilir.");

        RuleFor(phone)
        .NotEmpty().WithMessage("Telefon numarası zorunludur.")
        .Must(PhoneNumberUtility.IsValid)
        .WithMessage("Telefon numarası 0 (5XX) XXX XX XX formatında olmalıdır.");
    }

    protected void AddImageRules(
        Expression<Func<T, IFormFile?>> image)
    {
        RuleFor(image)
            .Must(HasAllowedExtension)
            .WithMessage("Sadece .jpg, .jpeg, .png ve .webp formatları desteklenir.")
            .Must(HasAllowedSize)
            .WithMessage("Dosya boyutu en fazla 10 MB olabilir.");
    }

    protected void AddRequiredPasswordRule(
        Expression<Func<T, string?>> password)
    {
        RuleFor(password)
            .NotEmpty().WithMessage("Şifre zorunludur.")
            .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.")
            .Must(HasUpperCase).WithMessage("Şifre en az 1 büyük harf içermelidir.")
            .Must(HasLowerCase).WithMessage("Şifre en az 1 küçük harf içermelidir.")
            .Must(HasDigit).WithMessage("Şifre en az 1 rakam içermelidir.")
            .Must(HasSpecialCharacter).WithMessage("Şifre en az 1 özel karakter içermelidir.");
    }

    protected void AddOptionalPasswordRule(
        Expression<Func<T, string?>> password)
    {
        var getter = password.Compile();

        RuleFor(password)
            .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.")
            .Must(HasUpperCase).WithMessage("Şifre en az 1 büyük harf içermelidir.")
            .Must(HasLowerCase).WithMessage("Şifre en az 1 küçük harf içermelidir.")
            .Must(HasDigit).WithMessage("Şifre en az 1 rakam içermelidir.")
            .Must(HasSpecialCharacter).WithMessage("Şifre en az 1 özel karakter içermelidir.")
            .When(model => !string.IsNullOrWhiteSpace(getter(model)));
    }

    protected void AddIdRule(
        Expression<Func<T, int>> id)
    {
        RuleFor(id)
            .GreaterThan(0)
            .WithMessage("Geçerli bir kullanıcı ID bilgisi giriniz.");
    }

    private static bool HasAllowedExtension(IFormFile? file)
    {
        if (file is null)
            return true;

        var extension = Path.GetExtension(file.FileName);

        return new[] { ".jpg", ".jpeg", ".png", ".webp" }
            .Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    private static bool HasAllowedSize(IFormFile? file) =>
        file is null || file.Length <= 10 * 1024 * 1024;

    private static bool HasUpperCase(string? value) =>
        !string.IsNullOrEmpty(value) && value.Any(char.IsUpper);

    private static bool HasLowerCase(string? value) =>
        !string.IsNullOrEmpty(value) && value.Any(char.IsLower);

    private static bool HasDigit(string? value) =>
        !string.IsNullOrEmpty(value) && value.Any(char.IsDigit);

    private static bool HasSpecialCharacter(string? value) =>
        !string.IsNullOrEmpty(value) &&
        value.Any(character => !char.IsLetterOrDigit(character));
}