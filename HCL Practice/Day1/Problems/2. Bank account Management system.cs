using System;

class BankAccount
{
    private decimal balance;

    public string AccountHolder { get; private set; }

    public BankAccount(string name, decimal initialBalance)
    {
        if (initialBalance < 500)
        {
            throw new ArgumentException(
                "Minimum initial balance must be 500");
        }

        AccountHolder = name;
        balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit Successful: " + amount);
        }
        else
        {
            Console.WriteLine("Invalid Deposit Amount");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid Withdrawal Amount");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient Balance");
        }
        else if (balance - amount < 500)
        {
            Console.WriteLine("Minimum Balance Must Be 500");
        }
        else
        {
            balance -= amount;
            Console.WriteLine("Withdrawal Successful: " + amount);
        }
    }

    public decimal GetBalance()
    {
        return balance;
    }
}

class Program
{
    static void Main()
    {
        string name = Console.ReadLine();
        decimal initialBalance = decimal.Parse(Console.ReadLine());
        decimal deposit = decimal.Parse(Console.ReadLine());
        decimal withdrawal = decimal.Parse(Console.ReadLine());

        try
        {
            BankAccount account =
                new BankAccount(name, initialBalance);

            Console.WriteLine("Account Holder: " + account.AccountHolder);
            Console.WriteLine("Initial Balance: " + account.GetBalance());

            account.Deposit(deposit);
            account.Withdraw(withdrawal);

            Console.WriteLine("Final Balance: " + account.GetBalance());
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
