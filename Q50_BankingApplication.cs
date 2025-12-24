using System;

namespace LabPractical.OtherUnit;

public class BankAccount
{
    public string AccountNumber { get; }
    public string OwnerName { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string accountNumber, string ownerName, decimal initialBalance = 0)
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit must be positive.");
        }

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal must be positive.");
        }

        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }

        Balance -= amount;
    }

    public override string ToString() => $"{OwnerName} ({AccountNumber}) - Balance: {Balance:C}";
}

public static class Q50_BankingApplication
{
    public static void Main()
    {
        var account = CreateAccount();

        while (true)
        {
            Console.WriteLine("\n1. Deposit\n2. Withdraw\n3. Check Balance\n4. Exit");
            Console.Write("Choose an option: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Amount to deposit: ");
                        account.Deposit(decimal.Parse(Console.ReadLine() ?? "0"));
                        Console.WriteLine("Deposit successful.");
                        break;
                    case "2":
                        Console.Write("Amount to withdraw: ");
                        account.Withdraw(decimal.Parse(Console.ReadLine() ?? "0"));
                        Console.WriteLine("Withdrawal successful.");
                        break;
                    case "3":
                        Console.WriteLine(account);
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static BankAccount CreateAccount()
    {
        Console.Write("Enter account number: ");
        var number = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter owner name: ");
        var name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter initial deposit: ");
        var initial = decimal.TryParse(Console.ReadLine(), out var value) ? value : 0m;
        return new BankAccount(number, name, initial);
    }
}

