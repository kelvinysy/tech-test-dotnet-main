using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services;

public class ChapsPaymentValidator : IPaymentSchemeValidator
{
    public bool IsPaymentValid(Account account, MakePaymentRequest request)
    {
        return account.Status == AccountStatus.Live;
    }
}