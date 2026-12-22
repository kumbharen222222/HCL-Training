using System;

class bankAccount
{
    int cust_id;
    string cust_name;
    string city;
    int accountNo;
    int balance;

    public void inputData(int cust_id, string cust_name, string city, int accountNo, int balance)
    {
        this.cust_id = cust_id;
        this.cust_name = cust_name;
        this.city = city;
        this.accountNo = accountNo;
        this.balance = balance;
    }

    public void displayData()
    {
        Console.WriteLine("\nCustomer Details");
        Console.WriteLine("ID: " + cust_id);
        Console.WriteLine("Name: " + cust_name);
        Console.WriteLine("City: " + city);
        Console.WriteLine("Account Number: " + accountNo);
        Console.WriteLine("Balance: " + balance);
    }

    public void deposit()
    {
        Console.Write("Enter amount to deposit: ");
        int amount = int.Parse(Console.ReadLine());

        balance += amount;

        Console.WriteLine("Amount deposited successfully.");
        Console.WriteLine("Current Balance: " + balance);
    }

    public virtual void withdraw()
    {
        Console.Write("Enter amount to withdraw: ");
        int amount = int.Parse(Console.ReadLine());

        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Amount withdrawn successfully.");
            Console.WriteLine("Current Balance: " + balance);
        }
        else
        {
            Console.WriteLine("Insufficient Balance.");
        }
    }
}

class savingAccount : bankAccount
{
    public override void withdraw()
    {
        base.withdraw();
    }
}

class program
{
    public static void Main()
    {
        int choice;

        bankAccount acc = new bankAccount();

        do
        {
            Console.WriteLine("\n========== MENU ==========");
            Console.WriteLine("1. Enter Customer Detail");
            Console.WriteLine("2. Show Customer Detail");
            Console.WriteLine("3. Deposit Amount");
            Console.WriteLine("4. Withdraw Amount");
            Console.WriteLine("5. Exit");
            Console.WriteLine("==========================");
            Console.Write("Enter Choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\nEnter Customer Details");

                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Account No: ");
                    int accNo = int.Parse(Console.ReadLine());

                    Console.Write("Balance: ");
                    int balance = int.Parse(Console.ReadLine());

                    acc.inputData(id, name, city, accNo, balance);

                    Console.WriteLine("Customer details saved successfully.");
                    break;

                case 2:
                    acc.displayData();
                    break;

                case 3:
                    acc.deposit();
                    break;

                case 4:
                    acc.withdraw();
                    break;

                case 5:
                    Console.WriteLine("Thank You!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

        } while (choice != 5);
    }
}


2.

using System;

abstract class bankAccount
{
    protected int cust_id;
    protected string cust_name;
    protected string city;
    protected int accountNo;
    protected int balance;

    public void inputData(int cust_id, string cust_name, string city,
                          int accountNo, int balance)
    {
        this.cust_id = cust_id;
        this.cust_name = cust_name;
        this.city = city;
        this.accountNo = accountNo;
        this.balance = balance;
    }

    public void displayData()
    {
        Console.WriteLine("\n----- Customer Details -----");
        Console.WriteLine("ID: " + cust_id);
        Console.WriteLine("Name: " + cust_name);
        Console.WriteLine("City: " + city);
        Console.WriteLine("Account Number: " + accountNo);
        Console.WriteLine("Balance: " + balance);
    }

    public abstract void deposit();
    public abstract void withdraw();
}

class savingAccount : bankAccount
{
    public override void deposit()
    {
        Console.Write("Enter amount to deposit: ");
        int amount = int.Parse(Console.ReadLine());

        balance += amount;

        Console.WriteLine("Amount deposited successfully.");
        Console.WriteLine("Current Balance: " + balance);
    }

    public override void withdraw()
    {
        Console.Write("Enter amount to withdraw: ");
        int amount = int.Parse(Console.ReadLine());

        if (amount <= balance)
        {
            balance -= amount;

            Console.WriteLine("Withdrawal from Saving Account successful.");
            Console.WriteLine("Current Balance: " + balance);
        }
        else
        {
            Console.WriteLine("Insufficient Balance.");
        }
    }
}

class currentAccount : bankAccount
{
    public override void deposit()
    {
        Console.Write("Enter amount to deposit: ");
        int amount = int.Parse(Console.ReadLine());

        balance += amount;

        Console.WriteLine("Amount deposited successfully.");
        Console.WriteLine("Current Balance: " + balance);
    }

    public override void withdraw()
    {
        Console.Write("Enter amount to withdraw: ");
        int amount = int.Parse(Console.ReadLine());

        if (amount <= balance + 5000)
        {
            balance -= amount;

            Console.WriteLine("Withdrawal from Current Account successful.");
            Console.WriteLine("Current Balance: " + balance);
            Console.WriteLine("Overdraft Facility Available: Rs.5000");
        }
        else
        {
            Console.WriteLine("Overdraft limit exceeded.");
        }
    }
}

class Interest1 : savingAccount
{
    public void calculateInterest()
    {
        double interest = balance * 0.04;

        Console.WriteLine("Interest Rate : 4%");
        Console.WriteLine("Interest Amount : " + interest);
        Console.WriteLine("Balance After Interest : " + (balance + interest));
    }
}

class Interest2 : currentAccount
{
    public void calculateInterest()
    {
        double interest = balance * 0.02;

        Console.WriteLine("Interest Rate : 2%");
        Console.WriteLine("Interest Amount : " + interest);
        Console.WriteLine("Balance After Interest : " + (balance + interest));
    }
}

class Program
{
    public static void Main()
    {
        int choice;
        int accountType;

        Console.WriteLine("Select Account Type");
        Console.WriteLine("1. Saving Account");
        Console.WriteLine("2. Current Account");
        Console.Write("Enter Choice: ");

        accountType = int.Parse(Console.ReadLine());

        if (accountType == 1)
        {
            Interest1 acc = new Interest1();

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Account No: ");
            int accNo = int.Parse(Console.ReadLine());

            Console.Write("Balance: ");
            int bal = int.Parse(Console.ReadLine());

            acc.inputData(id, name, city, accNo, bal);

            do
            {
                Console.WriteLine("\n========== MENU ==========");
                Console.WriteLine("1. Show Customer Detail");
                Console.WriteLine("2. Deposit Amount");
                Console.WriteLine("3. Withdraw Amount");
                Console.WriteLine("4. Calculate Interest");
                Console.WriteLine("5. Exit");
                Console.Write("Enter Choice: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        acc.displayData();
                        break;

                    case 2:
                        acc.deposit();
                        break;

                    case 3:
                        acc.withdraw();
                        break;

                    case 4:
                        acc.calculateInterest();
                        break;

                    case 5:
                        Console.WriteLine("Thank You!");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }

            } while (choice != 5);
        }
        else
        {
            Interest2 acc = new Interest2();

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Account No: ");
            int accNo = int.Parse(Console.ReadLine());

            Console.Write("Balance: ");
            int bal = int.Parse(Console.ReadLine());

            acc.inputData(id, name, city, accNo, bal);

            do
            {
                Console.WriteLine("\n========== MENU ==========");
                Console.WriteLine("1. Show Customer Detail");
                Console.WriteLine("2. Deposit Amount");
                Console.WriteLine("3. Withdraw Amount");
                Console.WriteLine("4. Calculate Interest");
                Console.WriteLine("5. Exit");
                Console.Write("Enter Choice: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        acc.displayData();
                        break;

                    case 2:
                        acc.deposit();
                        break;

                    case 3:
                        acc.withdraw();
                        break;

                    case 4:
                        acc.calculateInterest();
                        break;

                    case 5:
                        Console.WriteLine("Thank You!");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }

            } while (choice != 5);
        }
    }
}


