using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using Microsoft.Extensions.Options;

namespace ClearBank.DeveloperTest.Services;

public class PaymentService(
    IOptions<DataStoreOptions> dataStoreOptions,
    IDataStoreFactory dataStoreFactory,
    IPaymentSchemeValidatorFactory paymentSchemeValidatorFactory) : IPaymentService
{
    private readonly DataStoreOptions _dataStoreOptions = dataStoreOptions.Value;

    public MakePaymentResult MakePayment(MakePaymentRequest request)
    {
        var accountDataStore = dataStoreFactory.Create(_dataStoreOptions.Type);
        var paymentSchemeValidator = paymentSchemeValidatorFactory.GetPaymentSchemeValidator(request.PaymentScheme);
        var account = accountDataStore.GetAccount(request.DebtorAccountNumber);

        var result = new MakePaymentResult { Success = false };

        if (account == null
            || !account.AllowedPaymentSchemes.HasFlag(request.PaymentScheme.ToAllowedPaymentScheme())
            || !paymentSchemeValidator.IsPaymentValid(account, request))
            return result;

        result.Success = true;
        account.Balance -= request.Amount;
        accountDataStore.UpdateAccount(account);
        return result;
    }
}