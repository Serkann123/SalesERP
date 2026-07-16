
using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.Category
{
    public abstract class CategoryValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, string?>> nameSelector,
            Expression<Func<T, string?>> descriptionSelector)
        {
            RuleFor(nameSelector)
                .NotEmpty().WithMessage("Kategori adı boş geçilemez.")
                .MinimumLength(2).WithMessage("Kategori adı en az 2 karakter olmalıdır.")
                .MaximumLength(50).WithMessage("Kategori adı en fazla 50 karakter olabilir.")
                .NoHtml("Kategori adı HTML etiketi içeremez.");

            RuleFor(descriptionSelector)
                .MaximumLength(200).WithMessage("Açıklama 200 karakterden fazla olamaz.")
                .NoHtml("Açıklama HTML etiketi içeremez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0)
                .WithMessage("Geçerli bir kategori ID'si girilmelidir.");
        }
    }
}
