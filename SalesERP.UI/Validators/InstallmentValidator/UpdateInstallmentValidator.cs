using SalesERP.Shared.Validators.Installment;
using SalesERP.UI.Dtos.InstallmentDto;

namespace SalesERP.UI.Validators.InstallmentValidator
{
    public class UpdateInstallmentValidator : InstallmentValidatorBase<UpdateInstallmentDto>
    {
        public UpdateInstallmentValidator()
        {
            AddIdRule(x => x.InstallmentId);

            AddCommonRules(
                x => x.InvoiceId,
                x => x.InstallmentNumber,
                x => x.Amount,
                x => x.DueDate
            );
        }
    }
}