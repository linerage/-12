using System;

class Calculator
{
    public static double sloj(double a, double b)
    {
        return a + b;
    }

    public static double mun(double a, double b)
    {
        return a - b;
    }

    public static double umnj(double a, double b)
    {
        return a * b;
    }

    public static double del(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Ошибка: делить на 0 нельзя!");
            return 0;
        }
        return a / b;
    }
}
class c1
{
    static void Main()
    {
        double a = 10;
        double b = 5;

        Console.WriteLine($"10 + 5 = {Calculator.sloj(10, 5)}");
        Console.WriteLine($"10 - 5 = {Calculator.mun(10, 5)}");
        Console.WriteLine($"10 * 5 = {Calculator.umnj(10, 5)}");
        Console.WriteLine($"10 / 5 = {Calculator.del(10, 5)}");
        Console.WriteLine($"10 / 0 = {Calculator.del(10, 0)}");
    }
}