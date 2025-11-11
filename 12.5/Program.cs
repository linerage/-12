using System;

public class Settings
{
    private static readonly string _configFilePath;

    static Settings()
    {
        _configFilePath = "C:\\ProgramData\\MyApp\\config.xml";
    }

    public static void DisplayConfigPath()
    {
        Console.WriteLine($"Путь к файлу конфигурации: {_configFilePath}");
    }
}

class Program
{
    static void Main()
    {
        Settings.DisplayConfigPath();
        Console.ReadLine();
    }
}