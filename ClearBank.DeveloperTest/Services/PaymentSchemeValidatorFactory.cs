using System;
using System.Collections.Generic;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services;

public interface IPaymentSchemeValidatorFactory
{
    public IPaymentSchemeValidator GetPaymentSchemeValidator(PaymentScheme paymentScheme);
}

public class PaymentSchemeValidatorFactory : IPaymentSchemeValidatorFactory
{
    private readonly Dictionary<PaymentScheme, IPaymentSchemeValidator> _validators = new()
    {
        { PaymentScheme.Bacs, new BacsPaymentValidator() },
        { PaymentScheme.FasterPayments, new FasterPaymentsValidator() },
        { PaymentScheme.Chaps, new ChapsPaymentValidator() }
    };

    public IPaymentSchemeValidator GetPaymentSchemeValidator(PaymentScheme paymentScheme)
    {
        if (_validators.TryGetValue(paymentScheme, out var validator))
            return validator;

        throw new ArgumentException($"Unsupported payment scheme: {paymentScheme}");
    }
}