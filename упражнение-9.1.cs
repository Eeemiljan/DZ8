using System;

enum BankAccountType
{
    Current,
    Savings
}

class BankAccount
{
    private static int lastNumber = 1000;

    private int number;
    private decimal balance = 0m;
    private BankAccountType type = BankAccountType.Current;

    private static int GenerateNumber()
    {
        lastNumber++;
        return lastNumber;
    }

    public BankAccount()
    {
        number = GenerateNumber();
    }

    public BankAccount(decimal balance)
    {
        if (balance < 0)
        {
            throw new ArgumentException("Начальный баланс не может быть отрицательным.");
        }

        number = GenerateNumber();
        this.balance = balance;
    }

    public BankAccount(BankAccountType type)
    {
        number = GenerateNumber();
        this.type = type;
    }

    public BankAccount(decimal balance, BankAccountType type)
    {
        if (balance < 0)
        {
            throw new ArgumentException("Начальный баланс не может быть отрицательным.");
        }

        number = GenerateNumber();
        this.balance = balance;
        this.type = type;
    }

    public int GetNumber()
    {
        return number;
    }

    public decimal GetBalance()
    {
        return balance;
    }

    public BankAccountType GetAccountType()
    {
        return type;
    }

    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        balance = balance + amount;
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
        {
            return false;
        }

        balance = balance - amount;
        return true;
    }

    public bool TransferFrom(BankAccount fromAccount, decimal amount)
    {
        if (fromAccount == this)
        {
            return false;
        }

        if (!fromAccount.Withdraw(amount))
        {
            return false;
        }

        Deposit(amount);
        return true;
    }
}

class Program
{
    static void PrintAccount(BankAccount account)
    {
        Console.WriteLine(
            $"Счёт {account.GetNumber()}: баланс {account.GetBalance()}, тип {account.GetAccountType()}.");
    }

    static void Main()
    {
        Console.WriteLine("Упражнение 9.1. Конструкторы банковского счёта.");
        Console.WriteLine("Данные заданы в коде. Ввод не требуется.");

        BankAccount first = new BankAccount();
        BankAccount second = new BankAccount(15000m);
        BankAccount third = new BankAccount(BankAccountType.Savings);
        BankAccount fourth = new BankAccount(25000m, BankAccountType.Savings);

        PrintAccount(first);
        PrintAccount(second);
        PrintAccount(third);
        PrintAccount(fourth);
    }
}