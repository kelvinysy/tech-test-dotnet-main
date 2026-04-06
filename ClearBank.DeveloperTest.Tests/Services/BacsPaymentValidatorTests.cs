using AutoFixture.NUnit4;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using NUnit.Framework;

namespace ClearBank.DeveloperTest.Tests.Services;

[TestFixture]
public class BacsPaymentValidatorTests
{
    [Test, AutoData]
    public void IsPaymentValid_ReturnsTrue(Account account, MakePaymentRequest request)
    {
        // Arrange
        var sut = new BacsPaymentValidator();
        
        // Act
        var result = sut.IsPaymentValid(account, request);
        
        // Assert
        Assert.That(result, Is.True);
    }
}