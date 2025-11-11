using System;

public class Book
{
    private readonly string _isbn;
    private string _title;
    private string _author;
    public Book(string isbn, string title, string author)
    {
        _isbn = isbn;
        _title = title;
        _author = author;
    }
    public string ISBN => _isbn;
    public string Title
    {
        get => _title;
        set => _title = value;
    }
    public string Author
    {
        get => _author;
        set => _author = value;
    }

    public void DisplayBookInfo()
    {
        Console.WriteLine($"ISBN: {_isbn}");
        Console.WriteLine($"Название: {_title}");
        Console.WriteLine($"Автор: {_author}");
    }
}
class Program
{
    static void Main()
    {
        var book = new Book("978-5-699-12014-7", "Война и мир", "Лев Толстой");

        book.DisplayBookInfo();

        Console.WriteLine($"\nISBN нельзя изменить: {book.ISBN}");

        book.Title = "Война и мир (том 1)";
        Console.WriteLine($"\nНовое название: {book.Title}");

        Console.ReadLine();
    }
}