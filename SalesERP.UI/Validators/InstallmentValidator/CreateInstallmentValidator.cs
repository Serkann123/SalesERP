using SalesERP.Shared.Validators.Installment;
using SalesERP.UI.Dtos.InstallmentDto;

namespace SalesERP.UI.Validators.InstallmentValidator
{
    public class CreateInstallmentValidator : InstallmentValidatorBase<CreateInstallmentDto>
    {
        public CreateInstallmentValidator()
        {
            AddCommonRules(
                x => x.InvoiceId,
                x => x.InstallmentNumber,
                x => x.Amount,
                x => x.DueDate
            );
        }
    }
}