using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.RoleValidator
{
    public abstract class RoleValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, string?>> name,
            Expression<Func<T, string?>> description)
        {
            RuleFor(name)
                .NotEmpty().WithMessage("Rol Adı zorunludur.")
                .MinimumLength(3).WithMessage("Rol adı en az 3 karakter olmalıdır.")
                .MaximumLength(50).WithMessage("Rol adı en fazla 50 karakter olabilir.")
                .NoHtml("Rol adı HTML etiketi içeremez.");

            RuleFor(description)
                .MaximumLength(200).WithMessage("Açıklama 200 karakterden fazla olamaz")
                .NoHtml("Açıklama HTML etiketi içeremez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> id)
        {
            RuleFor(id)
                .GreaterThan(0).WithMessage("Geçerli bir Id giriniz.");
        }
    }
}