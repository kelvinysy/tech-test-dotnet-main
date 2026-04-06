using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services;

public interface IPaymentSchemeValidator
{
    public bool IsPaymentValid(Account account, MakePaymentRequest request);
}