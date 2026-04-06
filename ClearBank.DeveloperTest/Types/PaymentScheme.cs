using System;

namespace ClearBank.DeveloperTest.Types;

public enum PaymentScheme
{
    FasterPayments,
    Bacs,
    Chaps
}

public static class PaymentSchemeExtensions
{
    public static AllowedPaymentSchemes ToAllowedPaymentScheme(this PaymentScheme paymentScheme)
    {
        return paymentScheme switch
        {
            PaymentScheme.FasterPayments => AllowedPaymentSchemes.FasterPayments,
            PaymentScheme.Bacs => AllowedPaymentSchemes.Bacs,
            PaymentScheme.Chaps => AllowedPaymentSchemes.Chaps,
            _ => throw new ArgumentOutOfRangeException(nameof(paymentScheme),
                $"Unexpected payment scheme value: {paymentScheme}")
        };
    }
}