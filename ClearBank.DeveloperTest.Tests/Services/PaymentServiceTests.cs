using AutoFixture.NUnit4;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace ClearBank.DeveloperTest.Tests.Services;

[TestFixture]
public class PaymentServiceTests
{
    private Mock<IDataStore> _mockDataStore;
    private PaymentService _paymentService;

    [SetUp]
    public void Setup()
    {
        SetupMocks();
    }

    private void SetupMocks(bool isPaymentValid = true)
    {
        var options = Options.Create(new DataStoreOptions());
        _mockDataStore = new Mock<IDataStore>();
        var mockDataStoreFactory = new Mock<IDataStoreFactory>();
        mockDataStoreFactory.Setup(x => x.Create(It.IsAny<DataStoreType>())).Returns(_mockDataStore.Object);
        var paymentSchemeValidator = new Mock<IPaymentSchemeValidator>();
        paymentSchemeValidator.Setup(x => x.IsPaymentValid(It.IsAny<Account>(), It.IsAny<MakePaymentRequest>()))
            .Returns(isPaymentValid);
        var paymentSchemeValidatorFactory = new Mock<IPaymentSchemeValidatorFactory>();
        paymentSchemeValidatorFactory.Setup(x => x.GetPaymentSchemeValidator(It.IsAny<PaymentScheme>()))
            .Returns(paymentSchemeValidator.Object);

        _paymentService =
            new PaymentService(options, mockDataStoreFactory.Object, paymentSchemeValidatorFactory.Object);
    }

    [Test, AutoData]
    public void MakePayment_AccountIsNull_ReturnsFailure(MakePaymentRequest request)
    {
        // Arrange
        _mockDataStore.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns((Account)null);

        // Act
        var result = _paymentService.MakePayment(request);

        // Assert
        Assert.That(result.Success, Is.False);
        _mockDataStore.Verify(x => x.UpdateAccount(It.IsAny<Account>()), Times.Never);
    }

    [Test,
    InlineAutoData(AllowedPaymentSchemes.FasterPayments, PaymentScheme.Bacs),
    InlineAutoData(AllowedPaymentSchemes.FasterPayments, PaymentScheme.Chaps),
    InlineAutoData(AllowedPaymentSchemes.Bacs, PaymentScheme.FasterPayments),
    InlineAutoData(AllowedPaymentSchemes.Bacs, PaymentScheme.Chaps),
    InlineAutoData(AllowedPaymentSchemes.Chaps, PaymentScheme.FasterPayments),
    InlineAutoData(AllowedPaymentSchemes.Chaps, PaymentScheme.Bacs),
    InlineAutoData(AllowedPaymentSchemes.FasterPayments | AllowedPaymentSchemes.Bacs, PaymentScheme.Chaps),
    InlineAutoData(AllowedPaymentSchemes.FasterPayments | AllowedPaymentSchemes.Chaps, PaymentScheme.Bacs),
    InlineAutoData(AllowedPaymentSchemes.Bacs | AllowedPaymentSchemes.Chaps, PaymentScheme.FasterPayments)]
    public void MakePayment_AccountDoesNotHavePaymentScheme_ReturnsFailure(AllowedPaymentSchemes allowedPaymentSchemes,
        PaymentScheme paymentScheme, Account account, MakePaymentRequest request)
    {
        // Arrange
        account.AllowedPaymentSchemes = allowedPaymentSchemes;
        request.PaymentScheme = paymentScheme;

        _mockDataStore.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(account);

        var startingBalance = account.Balance;

        // Act
        var result = _paymentService.MakePayment(request);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(account.Balance, Is.EqualTo(startingBalance));
        _mockDataStore.Verify(x => x.UpdateAccount(It.IsAny<Account>()), Times.Never);
    }
    
    [Test, AutoData]
    public void MakePayment_PaymentSchemeValidatorReturnsFalse_ReturnsFailure(Account account, MakePaymentRequest request)
    {
        // Arrange
        SetupMocks(isPaymentValid: false);
        account.AllowedPaymentSchemes |= request.PaymentScheme.ToAllowedPaymentScheme();

        _mockDataStore.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(account);

        var startingBalance = account.Balance;

        // Act
        var result = _paymentService.MakePayment(request);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(account.Balance, Is.EqualTo(startingBalance));
        _mockDataStore.Verify(x => x.UpdateAccount(It.IsAny<Account>()), Times.Never);
    }

    [Test, AutoData]
    public void MakePayment_PaymentSchemeValidatorReturnsTrue_ReturnsSuccess(Account account,
        MakePaymentRequest request)
    {
        SetupMocks(isPaymentValid: true);
        account.AllowedPaymentSchemes |= request.PaymentScheme.ToAllowedPaymentScheme();
        
        _mockDataStore.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(account);
        var startingBalance = account.Balance;
        
        var result = _paymentService.MakePayment(request);
        
        Assert.That(result.Success, Is.True);
        Assert.That(account.Balance, Is.EqualTo(startingBalance - request.Amount));
        _mockDataStore.Verify(x => x.UpdateAccount(It.IsAny<Account>()), Times.Once);
    }
}