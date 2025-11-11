using System;

public class ObjectCounter
{
    private static int _count = 0;
    public ObjectCounter()
    {
        _count++;
        Console.WriteLine($"Создан объект. Всего объектов: {_count}");
    }
    public static void DisplayCount()
    {
        Console.WriteLine($"Текущее количество объектов: {_count}");
    }
}
class Program
{
    static void Main()
    {

        Console.WriteLine("Начальное состояние:");
        ObjectCounter.DisplayCount();

        Console.WriteLine("\nПервый объект:");
        var obj1 = new ObjectCounter();

        Console.WriteLine("\n Второй объект:");
        var obj2 = new ObjectCounter();

        Console.WriteLine("\nИтоговое состояние:");
        ObjectCounter.DisplayCount();

        Console.ReadLine();
    }
}
