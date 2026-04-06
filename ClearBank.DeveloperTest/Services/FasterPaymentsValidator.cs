using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services;

public class FasterPaymentsValidator : IPaymentSchemeValidator
{
    public bool IsPaymentValid(Account account, MakePaymentRequest request)
    {
        return account.Balance >= request.Amount;
    }
}