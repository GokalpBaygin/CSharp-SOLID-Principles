
using UnityEngine;

// Defines a common abstraction for payment services.
public interface IPaymentService
{
    void ProcessPayment(decimal amount);
}

public class CreditCardPayment : IPaymentService
{
    public void ProcessPayment(decimal amount)
    {
        Debug.Log($"Credit card payment: {amount} TRY.");
    }
}

public class CashPayment : IPaymentService
{
    public void ProcessPayment(decimal amount)
    {
        Debug.Log($"Cash payment: {amount} TRY.");
    }
}

public class BankTransferPayment : IPaymentService
{
    public void ProcessPayment(decimal amount)
    {
        Debug.Log($"Bank transfer payment: {amount} TRY.");
    }
}

// Depends on an abstraction rather than a concrete service.
public class PaymentManagementSystem
{
    private readonly IPaymentService service;

    // Constructor Dependency Injection.
    public PaymentManagementSystem(IPaymentService service)
    {
        this.service = service;
    }

    public void ExecutePayment(decimal amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("Invalid payment amount!");
        }
        else
        {
            service.ProcessPayment(amount);
        }
    }
}

// A new payment service can be added without
// modifying the existing payment management system.
public class DigitalWalletPayment : IPaymentService
{
    public void ProcessPayment(decimal amount)
    {
        Debug.Log($"Digital wallet payment: {amount} TRY.");
    }
}

public class DIPDemo : MonoBehaviour
{
    [ContextMenu("Run DIP Tests")]
    private void RunDIPTests()
    {
        CreditCardPayment creditCard =
            new CreditCardPayment();

        CashPayment cash =
            new CashPayment();

        BankTransferPayment bankTransfer =
            new BankTransferPayment();

        DigitalWalletPayment digitalWallet =
            new DigitalWalletPayment();

        PaymentManagementSystem service1 =
            new PaymentManagementSystem(creditCard);

        PaymentManagementSystem service2 =
            new PaymentManagementSystem(cash);

        PaymentManagementSystem service3 =
            new PaymentManagementSystem(bankTransfer);

        PaymentManagementSystem service4 =
            new PaymentManagementSystem(digitalWallet);

        // Tests 1-4: Valid payment operations.
        service1.ExecutePayment(1000);
        service2.ExecutePayment(500);
        service3.ExecutePayment(750);
        service4.ExecutePayment(1250);

        // Tests 5-6: Invalid payment amounts.
        service1.ExecutePayment(0);
        service2.ExecutePayment(-200);

        // Tests 7-8: Additional valid payments.
        service3.ExecutePayment(1500);
        service4.ExecutePayment(2500);
    }
}
