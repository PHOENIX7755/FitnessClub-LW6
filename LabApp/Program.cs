using LabApp.Models;
using LabApp.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---- Завдання 1: RectangleService (варіант 9) ----
var rectangles = new RectangleService();
Console.WriteLine("=== RectangleService ===");
Console.WriteLine($"Площа 3x4      = {rectangles.GetArea(3, 4)}");
Console.WriteLine($"Периметр 3x4   = {rectangles.GetPerimeter(3, 4)}");
Console.WriteLine($"5x5 квадрат?   = {rectangles.IsSquare(5, 5)}");
Console.WriteLine(rectangles.Describe(2.5, 4));

var list = new List<Rectangle> { new(1, 2), new(3, 4), new(2, 2) };
Console.WriteLine($"Найбільший     = {rectangles.FindLargest(list)}");

try
{
    rectangles.GetArea(-1, 4);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Виняток: {ex.GetType().Name}: {ex.Message}");
}

// ---- Завдання 3: CurrencyConverter (варіант 14) ----
var converter = new CurrencyConverter();
Console.WriteLine();
Console.WriteLine("=== CurrencyConverter ===");
Console.WriteLine($"100 USD -> UAH (41.25)  = {converter.Convert(100m, 41.25m)}");
Console.WriteLine($"1000 UAH -> USD (41.25) = {converter.ConvertBack(1000m, 41.25m)}");
try
{
    converter.Convert(100m, 0m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Виняток: {ex.GetType().Name}: {ex.Message}");
}
