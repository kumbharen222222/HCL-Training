using System;
using System.Globalization;

abstract class BankAccount
{
    protected BankAccount(int customerId, string customerName, string city,
        string accountNumber, decimal openingBalance)
    {
        CustomerId = customerId;
        CustomerName = customerName;
        City = city;
        AccountNumber = accountNumber;
        Balance = openingBalance;
    }

    public int CustomerId { get; private set; }
    public string CustomerName { get; private set; }
    public string City { get; private set; }
    public string AccountNumber { get; private set; }
    public decimal Balance { get; private set; }
    public abstract decimal InterestRate { get; }
    public abstract string AccountType { get; }

    public void DisplayDetails()
    {
        Console.WriteLine("\n----- Customer Details -----");
        Console.WriteLine("Account Type: " + AccountType);
        Console.WriteLine("ID: " + CustomerId);
        Console.WriteLine("Name: " + CustomerName);
        Console.WriteLine("City: " + City);
        Console.WriteLine("Account Number: " + AccountNumber);
        Console.WriteLine("Balance: " + FormatMoney(Balance));
    }

    public void Deposit(decimal amount)
    {
        ValidatePositiveAmount(amount);
        Balance = checked(Balance + amount);
    }

    public abstract void Withdraw(decimal amount);

    public decimal ApplyInterest()
    {
        decimal interest = checked(Balance * InterestRate);
        Balance = checked(Balance + interest);
        return interest;
    }

    protected void ReduceBalance(decimal amount)
    {
        Balance = checked(Balance - amount);
    }

    protected static void ValidatePositiveAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                "amount", "Amount must be greater than zero.");
        }
    }

    protected static string FormatMoney(decimal amount)
    {
        return "Rs. " + amount.ToString("0.00", CultureInfo.CurrentCulture);
    }
}

sealed class SavingAccount : BankAccount
{
    public SavingAccount(int customerId, string customerName, string city,
        string accountNumber, decimal openingBalance)
        : base(customerId, customerName, city, accountNumber, openingBalance)
    {
    }

    public override decimal InterestRate
    {
        get { return 0.04m; }
    }

    public override string AccountType
    {
        get { return "Saving Account"; }
    }

    public override void Withdraw(decimal amount)
    {
        ValidatePositiveAmount(amount);
        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient balance.");
        }

        ReduceBalance(amount);
    }
}

sealed class CurrentAccount : BankAccount
{
    private const decimal OverdraftLimit = 5000m;

    public CurrentAccount(int customerId, string customerName, string city,
        string accountNumber, decimal openingBalance)
        : base(customerId, customerName, city, accountNumber, openingBalance)
    {
    }

    public override decimal InterestRate
    {
        get { return 0.02m; }
    }

    public override string AccountType
    {
        get { return "Current Account"; }
    }

    public override void Withdraw(decimal amount)
    {
        ValidatePositiveAmount(amount);
        if (amount > Balance + OverdraftLimit)
        {
            throw new InvalidOperationException(
                "Withdrawal exceeds the Rs. 5000 overdraft limit.");
        }

        ReduceBalance(amount);
    }
}

class Program
{
    private static void Main()
    {
        try
        {
            BankAccount account = CreateAccount();
            RunMenu(account);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nInput ended. Exiting.");
        }
    }

    private static BankAccount CreateAccount()
    {
        Console.WriteLine("Select Account Type");
        Console.WriteLine("1. Saving Account");
        Console.WriteLine("2. Current Account");
        int accountType = ReadInteger("Enter Choice: ", 1, 2);

        int customerId = ReadInteger("ID: ", 1, int.MaxValue);
        string customerName = ReadRequiredText("Name: ");
        string city = ReadRequiredText("City: ");
        string accountNumber = ReadRequiredText("Account No: ");
        decimal openingBalance = ReadDecimal("Opening Balance: ", 0m);

        if (accountType == 1)
        {
            return new SavingAccount(
                customerId, customerName, city, accountNumber, openingBalance);
        }

        return new CurrentAccount(
            customerId, customerName, city, accountNumber, openingBalance);
    }

    private static void RunMenu(BankAccount account)
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n========== MENU ==========");
            Console.WriteLine("1. Show Customer Details");
            Console.WriteLine("2. Deposit Amount");
            Console.WriteLine("3. Withdraw Amount");
            Console.WriteLine("4. Apply Interest");
            Console.WriteLine("5. Exit");

            int choice = ReadInteger("Enter Choice: ", 1, 5);
            try
            {
                switch (choice)
                {
                    case 1:
                        account.DisplayDetails();
                        break;
                    case 2:
                        account.Deposit(ReadPositiveDecimal("Enter amount to deposit: "));
                        Console.WriteLine("Deposit successful.");
                        Console.WriteLine("Current Balance: " + FormatMoney(account.Balance));
                        break;
                    case 3:
                        account.Withdraw(ReadPositiveDecimal("Enter amount to withdraw: "));
                        Console.WriteLine("Withdrawal successful.");
                        Console.WriteLine("Current Balance: " + FormatMoney(account.Balance));
                        break;
                    case 4:
                        decimal interest = account.ApplyInterest();
                        Console.WriteLine("Interest credited: " + FormatMoney(interest));
                        Console.WriteLine("Current Balance: " + FormatMoney(account.Balance));
                        break;
                    case 5:
                        Console.WriteLine("Thank you!");
                        running = false;
                        break;
                }
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("The amount is too large to process.");
            }
        }
    }

    private static int ReadInteger(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLine();
            int value;
            if (int.TryParse(input, out value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine("Enter a whole number between "
                + minimum + " and " + maximum + ".");
        }
    }

    private static decimal ReadDecimal(string prompt, decimal minimum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLine();
            decimal value;
            if (decimal.TryParse(input, NumberStyles.Number,
                CultureInfo.CurrentCulture, out value) && value >= minimum)
            {
                return value;
            }

            Console.WriteLine("Enter a valid amount of at least "
                + minimum.ToString("0.00", CultureInfo.CurrentCulture) + ".");
        }
    }

    private static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            decimal amount = ReadDecimal(prompt, 0m);
            if (amount > 0m)
            {
                return amount;
            }

            Console.WriteLine("Amount must be greater than zero.");
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("This value cannot be empty.");
        }
    }

    private static string ReadLine()
    {
        string input = Console.ReadLine();
        if (input == null)
        {
            throw new EndOfStreamException();
        }

        return input;
    }

    private static string FormatMoney(decimal amount)
    {
        return "Rs. " + amount.ToString("0.00", CultureInfo.CurrentCulture);
    }
}
