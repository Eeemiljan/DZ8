using System;

class Song
{
    private string name = "";
    private string author = "";
    private Song? prev;

    public Song()
    {
    }

    public Song(string name, string author)
    {
        this.name = name;
        this.author = author;
        prev = null;
    }

    public Song(string name, string author, Song? prev)
    {
        this.name = name;
        this.author = author;
        this.prev = prev;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    public void SetAuthor(string author)
    {
        this.author = author;
    }

    public void SetPrev(Song? prev)
    {
        this.prev = prev;
    }

    public string Title()
    {
        return name + " — " + author;
    }

    public void Print()
    {
        Console.WriteLine(Title());

        if (prev == null)
        {
            Console.WriteLine("  Предыдущей песни нет.");
        }
        else
        {
            Console.WriteLine($"  Предыдущая: {prev.Title()}");
        }
    }

    public override bool Equals(object? other)
    {
        Song? song = other as Song;

        if (song == null)
        {
            return false;
        }

        return name == song.name && author == song.author;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(name, author);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 9.1. Конструкторы песен.");
        Console.WriteLine("Учебные данные заданы в коде. Ввод не требуется.");
        Console.WriteLine();

        Song first = new Song("Утро", "Анна");
        Song second = new Song("Огни города", "Илья", first);

        Song mySong = new Song();
        mySong.SetName("Дорога домой");
        mySong.SetAuthor("Лена");
        mySong.SetPrev(second);

        first.Print();
        second.Print();
        mySong.Print();
    }
}