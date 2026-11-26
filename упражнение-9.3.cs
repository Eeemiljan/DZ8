using System;
using System.Collections;
using System.IO;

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

    public string Format()
    {
        return $"{time:dd.MM.yyyy HH:mm:ss} | {amount:+0.00;-0.00}";
    }

    public void Print()
    {
        Console.WriteLine(Format());
    }
}

class BankAccount : IDisposable
{
    private static int lastNumber = 1000;

    private int number;
    private decimal balance = 0m;
    private BankAccountType type = BankAccountType.Current;
    private Queue transactions = new Queue();
    private bool disposed = false;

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
        if (disposed || amount <= 0 || amount > decimal.MaxValue - balance)
        {
            return false;
        }

        balance = balance + amount;
        transactions.Enqueue(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (disposed || amount <= 0 || amount > balance)
        {
            return false;
        }

        balance = balance - amount;
        transactions.Enqueue(new BankTransaction(-amount));
        return true;
    }

    public bool TransferFrom(BankAccount fromAccount, decimal amount)
    {
        if (disposed || fromAccount == this || amount > decimal.MaxValue - balance)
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

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        string[] lines = new string[transactions.Count];
        int i = 0;

        foreach (BankTransaction transaction in transactions)
        {
            lines[i] = transaction.Format();
            i++;
        }

        string fileName = $"transactions-{number}.txt";
        File.WriteAllLines(fileName, lines);

        disposed = true;
        GC.SuppressFinalize(this);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 9.3. Сохранение банковских операций в файл.");
        Console.WriteLine("Суммы заданы в коде. Ввод не требуется.");

        BankAccount account = new BankAccount(1000m, BankAccountType.Current);

        account.Deposit(500m);
        account.Withdraw(200m);

        account.PrintTransactions();
        Console.WriteLine($"Итоговый баланс: {account.GetBalance():F2}");

        account.Dispose();
        Console.WriteLine($"История сохранена в transactions-{account.GetNumber()}.txt.");
    }
}