using System;
using System.Collections;

enum BankAccountType
{
    Current,
    Savings
}

class BankTransaction
{
    private readonly DateTime time;
    private readonly decimal amount;

    public BankTransaction(decimal amount)
    {
        time = DateTime.Now;
        this.amount = amount;
    }

    public void Print()
    {
        Console.WriteLine($"{time:dd.MM.yyyy HH:mm:ss} | {amount:+0.00;-0.00}");
    }
}

class BankAccount
{
    private static int lastNumber = 1000;

    private int number;
    private decimal balance = 0m;
    private BankAccountType type = BankAccountType.Current;
    private Queue transactions = new Queue();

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
        transactions.Enqueue(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
        {
            return false;
        }

        balance = balance - amount;
        transactions.Enqueue(new BankTransaction(-amount));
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

    public void PrintTransactions()
    {
        Console.WriteLine($"Операции по счёту {number}:");

        foreach (BankTransaction transaction in transactions)
        {
            transaction.Print();
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 9.2. Очередь банковских операций.");
        Console.WriteLine("Суммы заданы в коде. Ввод не требуется.");

        BankAccount account = new BankAccount(1000m, BankAccountType.Current);

        Console.WriteLine($"Начальный баланс: {account.GetBalance():F2}");

        account.Deposit(500m);
        account.Withdraw(200m);

        if (!account.Withdraw(2000m))
        {
            Console.WriteLine("Снятие 2000 отклонено.");
        }

        account.PrintTransactions();
        Console.WriteLine($"Итоговый баланс: {account.GetBalance():F2}");
    }
}