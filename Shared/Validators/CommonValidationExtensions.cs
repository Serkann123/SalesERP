using FluentValidation;

namespace SalesERP.Shared.Validators
{
    public static class CommonValidationExtensions
    {
        public static IRuleBuilderOptions<T, string?> NoHtml<T>(
            this IRuleBuilder<T, string?> ruleBuilder,
            string message)
        {
            return ruleBuilder
                .Must(value =>
                    string.IsNullOrEmpty(value) ||
                    (!value.Contains('<') && !value.Contains('>')))
                .WithMessage(message);
        }
    }
}