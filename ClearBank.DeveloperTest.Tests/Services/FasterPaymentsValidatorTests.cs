using AutoFixture.NUnit4;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using NUnit.Framework;

namespace ClearBank.DeveloperTest.Tests.Services;

public class FasterPaymentsValidatorTests
{
    [Test, AutoData]
    public void IsPaymentValid_AccountSufficientBalance_ReturnsTrue(Account account, MakePaymentRequest request)
    {
        // Arrange
        var sut = new FasterPaymentsValidator();
        request.Amount = 100;
        account.Balance = 105;
        
        // Act
        var result = sut.IsPaymentValid(account, request);
        
        // Assert
        Assert.That(result, Is.True);
    }
    
    [Test, AutoData]
    public void IsPaymentValid_AccountBalanceEqualsRequestAmount_ReturnsTrue(Account account, MakePaymentRequest request)
    {
        // Arrange
        var sut = new FasterPaymentsValidator();
        request.Amount = 100;
        account.Balance = 100;
        
        // Act
        var result = sut.IsPaymentValid(account, request);
        
        // Assert
        Assert.That(result, Is.True);
    }
    
    [Test, AutoData]
    public void IsPaymentValid_AccountBalanceLessThanRequestAmount_ReturnsFalse(Account account, MakePaymentRequest request)
    {
        // Arrange
        var sut = new FasterPaymentsValidator();
        request.Amount = 100;
        account.Balance = 1;
        
        // Act
        var result = sut.IsPaymentValid(account, request);
        
        // Assert
        Assert.That(result, Is.False);
    }
}