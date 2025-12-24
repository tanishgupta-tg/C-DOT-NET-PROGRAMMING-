using System;

namespace LabPractical.OtherUnit;

public interface IPaymentMethod
{
    bool ValidatePaymentDetails();
    void ProcessPayment();
    string GetPaymentMethodName();
}

public abstract class PaymentMethodBase : IPaymentMethod
{
    protected readonly string paymentMethodName;
    protected decimal TransactionAmount { get; private set; }

    protected PaymentMethodBase(string name)
    {
        paymentMethodName = name;
    }

    public string GetPaymentMethodName() => paymentMethodName;

    public abstract bool ValidatePaymentDetails();
    public abstract void ProcessPayment();
    protected abstract decimal CalculateTransactionFees();

    protected void SetTransactionAmount(decimal amount) => TransactionAmount = amount;

    protected void DisplayFee()
    {
        Console.WriteLine($"Fees for {paymentMethodName}: {CalculateTransactionFees():C}");
    }
}

public class CreditCardPayment : PaymentMethodBase
{
    public CreditCardPayment() : base("Credit Card")
    {
    }

    public override bool ValidatePaymentDetails()
    {
        Console.WriteLine("Validating credit card number, expiry, and CVV.");
        return true;
    }

    public override void ProcessPayment()
    {
        SetTransactionAmount(1500m);
        if (!ValidatePaymentDetails())
        {
            Console.WriteLine("Credit card validation failed.");
            return;
        }

        Console.WriteLine("Processing credit card payment...");
        DisplayFee();
    }

    protected override decimal CalculateTransactionFees() => TransactionAmount * 0.025m;
}

public class PayPalPayment : PaymentMethodBase
{
    public PayPalPayment() : base("PayPal")
    {
    }

    public override bool ValidatePaymentDetails()
    {
        Console.WriteLine("Validating PayPal account and token.");
        return true;
    }

    public override void ProcessPayment()
    {
        SetTransactionAmount(800m);
        Console.WriteLine("Processing PayPal payment...");
        DisplayFee();
    }

    protected override decimal CalculateTransactionFees() => TransactionAmount * 0.03m + 5m;
}

public class BankTransferPayment : PaymentMethodBase
{
    public BankTransferPayment() : base("Bank Transfer")
    {
    }

    public override bool ValidatePaymentDetails()
    {
        Console.WriteLine("Validating account number and IFSC.");
        return true;
    }

    public override void ProcessPayment()
    {
        SetTransactionAmount(5000m);
        Console.WriteLine("Processing bank transfer...");
        DisplayFee();
    }

    protected override decimal CalculateTransactionFees() => 25m;
}

public static class Q45_PaymentSystem
{
    public static void Main()
    {
        IPaymentMethod[] methods =
        {
            new CreditCardPayment(),
            new PayPalPayment(),
            new BankTransferPayment()
        };

        foreach (var method in methods)
        {
            Console.WriteLine($"\nPayment method: {method.GetPaymentMethodName()}");
            method.ProcessPayment();
        }
    }
}

