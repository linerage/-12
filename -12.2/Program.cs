using System;

class ProgramConfig
{
    private const string ver = "1.1.1";
    private const string name = " Вася Пупкин";
    private const string nameProg = "С# and java";

    public static void info()
    {
        Console.WriteLine($"Версия приложения: {ver}");
        Console.WriteLine($"Имя создателя: {name}");
        Console.WriteLine($"Название приложения: {nameProg}");
    }
    class ty2
    {
        static void Main()
        {
            ProgramConfig.info();
        }
    }
}
