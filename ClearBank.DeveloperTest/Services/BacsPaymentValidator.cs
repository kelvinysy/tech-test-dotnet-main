using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services;

public class BacsPaymentValidator : IPaymentSchemeValidator
{
    public bool IsPaymentValid(Account account, MakePaymentRequest request)
    {
        return true;
    }
}