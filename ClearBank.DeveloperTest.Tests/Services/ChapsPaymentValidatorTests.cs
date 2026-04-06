using AutoFixture.NUnit4;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using NUnit.Framework;

namespace ClearBank.DeveloperTest.Tests.Services;

public class ChapsPaymentValidatorTests
{
    [Test, AutoData]
    public void IsPaymentValid_AccountStatusLive_ReturnsTrue(Account account, MakePaymentRequest request)
    {
        // Arrange
        var sut = new ChapsPaymentValidator();
        account.Status = AccountStatus.Live;
        
        // Act
        var result = sut.IsPaymentValid(account, request);
        
        // Assert
        Assert.That(result, Is.True);
    }
    
    [Test,
     InlineAutoData(AccountStatus.Disabled),
     InlineAutoData(AccountStatus.InboundPaymentsOnly)]
    public void IsPaymentValid_AccountStatusLive_ReturnsFalse(AccountStatus accountStatus, Account account, MakePaymentRequest request)
    {
        // Arrange
        var sut = new ChapsPaymentValidator();
        account.Status = accountStatus;
        
        // Act
        var result = sut.IsPaymentValid(account, request);
        
        // Assert
        Assert.That(result, Is.False);
    }
}