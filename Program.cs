using HtmlAgilityPack;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml;


namespace MathLibrary
{
    public class MathTools
    {
        public int Add(int a, int b) => a + b;
        public int Multiply(int a, int b) => a * b;
    }
}


public delegate void Logger(string message);


public class Thermometer
{
    public event EventHandler<string> TemperatureTooHigh;

    public void Measure(int value)
    {
        Console.WriteLine($"Измеренная температура: {value}°C");

        if (value > 100)
        {
            TemperatureTooHigh?.Invoke(this, $"ВНИМАНИЕ! Температура {value}°C превышает допустимый предел 100°C!");
        }
    }
}

public class StringProcessor
{
    public void PrintLength(string? input)
    {
        if (input is null)
        {
            Console.WriteLine("Строка отсутствует (null)");
        }
        else if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Строка пустая или содержит только пробелы");
        }
        else
        {
            Console.WriteLine($"Длина строки: {input.Length}");
        }
    }
}


public class SmartLight
{
    private bool _isOn;
    private int _brightness;

    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (_isOn != value)
            {
                _isOn = value;
                OnStateChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public int Brightness
    {
        get => _brightness;
        set
        {
            if (value < 0) _brightness = 0;
            else if (value > 100) _brightness = 100;
            else _brightness = value;
        }
    }

    public event EventHandler OnStateChanged;

    public SmartLight()
    {
        _isOn = false;
        _brightness = 50;
    }

    public void Toggle()
    {
        IsOn = !IsOn;
    }

    public string ToJson()
    {
        var state = new
        {
            IsOn = _isOn,
            Brightness = _brightness,
            Status = _isOn ? "Включена" : "Выключена"
        };

        return JsonConvert.SerializeObject(state, Newtonsoft.Json.Formatting.Indented);
    }

    public static SmartLight FromJson(string json)
    {
        var state = JsonConvert.DeserializeObject<dynamic>(json);
        var light = new SmartLight
        {
            IsOn = state.IsOn,
            Brightness = state.Brightness
        };
        return light;
    }
}


public class HtmlDownloader
{
    public string GetPageTitle(string url)
    {
        try
        {
            var web = new HtmlWeb();
            var doc = web.Load(url);
            var titleNode = doc.DocumentNode.SelectSingleNode("//title");

            if (titleNode != null)
            {
                return titleNode.InnerText.Trim();
            }

            return "Заголовок не найден";
        }
        catch (Exception ex)
        {
            return $"Ошибка: {ex.Message}";
        }
    }
}

class Program
{
   
    static void LogToConsole(string message)
    {
        Console.WriteLine($"[ЛОГ] {DateTime.Now:HH:mm:ss}: {message}");
    }

    
    static void OnTemperatureTooHigh(object sender, string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"СОБЫТИЕ: {message}");
        Console.ResetColor();
    }

    
    static void OnLightStateChanged(object sender, EventArgs e)
    {
        var light = (SmartLight)sender;
        Console.WriteLine($"Свет {(light.IsOn ? "включён" : "выключен")} (яркость: {light.Brightness}%)");
    }

    static async Task Main()
    {
        Console.WriteLine("=== ЗАДАНИЕ 1: Создание собственной библиотеки классов ===");
        var mathTools = new MathLibrary.MathTools();
        Console.WriteLine($"5 + 3 = {mathTools.Add(5, 3)}");
        Console.WriteLine($"5 * 3 = {mathTools.Multiply(5, 3)}");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 2: Установка и использование NuGet-пакета ===");
        var downloader = new HtmlDownloader();
        var title = downloader.GetPageTitle("https://example.com");
        Console.WriteLine($"Заголовок страницы example.com: {title}");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 3: Делегаты ===");
        Logger logger = LogToConsole;
        logger("Тестовое сообщение через делегат");
        logger("Второе сообщение");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 4: Событие в классе ===");
        var thermometer = new Thermometer();
        thermometer.TemperatureTooHigh += OnTemperatureTooHigh;

        thermometer.Measure(50);
        thermometer.Measure(80);
        thermometer.Measure(120);
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 5: Работа с null ===");
        var stringProcessor = new StringProcessor();

        stringProcessor.PrintLength("Hello World!");
        stringProcessor.PrintLength("");
        stringProcessor.PrintLength("   ");
        stringProcessor.PrintLength(null);
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 6: Мини-проект «Умный дом» ===");
        var smartLight = new SmartLight();
        smartLight.OnStateChanged += OnLightStateChanged;

        Console.WriteLine("Тестирование умной лампы:");
        smartLight.Toggle();
        smartLight.Brightness = 75;
        smartLight.Toggle();
        smartLight.Toggle();
        smartLight.Brightness = 25;

        Console.WriteLine("\nСериализация в JSON:");
        string json = smartLight.ToJson();
        Console.WriteLine(json);

        Console.WriteLine("\nДесериализация из JSON:");
        var restoredLight = SmartLight.FromJson(json);
        Console.WriteLine($"Восстановленная лампа: Включена={restoredLight.IsOn}, Яркость={restoredLight.Brightness}%");
    }
}