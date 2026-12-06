using System.Globalization;
using LabApp.Models;

namespace LabApp.Services;

/// <summary>
/// Варіант 9. RectangleService — робота з прямокутниками.
/// Методи: GetArea, GetPerimeter, IsSquare, Describe, FindLargest.
/// Винятки: ArgumentException (від'ємна або некоректна сторона), ArgumentNullException.
/// </summary>
public class RectangleService
{
    /// <summary>Площа прямокутника: width * height.</summary>
    public double GetArea(double width, double height)
    {
        ValidateSides(width, height);
        return width * height;
    }

    /// <summary>Периметр прямокутника: 2 * (width + height).</summary>
    public double GetPerimeter(double width, double height)
    {
        ValidateSides(width, height);
        return 2 * (width + height);
    }

    /// <summary>Чи є прямокутник квадратом (сторони рівні та більші за нуль).</summary>
    public bool IsSquare(double width, double height)
    {
        ValidateSides(width, height);
        return width > 0 && Math.Abs(width - height) < 1e-9;
    }

    /// <summary>Текстовий опис: "Rectangle 3x4: area=12, perimeter=14".</summary>
    public string Describe(double width, double height)
    {
        var area = GetArea(width, height);
        var perimeter = GetPerimeter(width, height);
        var kind = IsSquare(width, height) ? "Square" : "Rectangle";
        return string.Format(CultureInfo.InvariantCulture,
            "{0} {1}x{2}: area={3}, perimeter={4}", kind, width, height, area, perimeter);
    }

    /// <summary>
    /// Повертає прямокутник із найбільшою площею (той самий об'єкт зі списку)
    /// або null, якщо список порожній.
    /// </summary>
    public Rectangle? FindLargest(IEnumerable<Rectangle> rectangles)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        Rectangle? largest = null;
        var maxArea = double.MinValue;
        foreach (var r in rectangles)
        {
            var area = GetArea(r.Width, r.Height);
            if (area > maxArea)
            {
                maxArea = area;
                largest = r;
            }
        }
        return largest;
    }

    private static void ValidateSides(double width, double height)
    {
        if (double.IsNaN(width) || double.IsInfinity(width))
            throw new ArgumentException("Ширина має бути скінченним числом.", nameof(width));
        if (double.IsNaN(height) || double.IsInfinity(height))
            throw new ArgumentException("Висота має бути скінченним числом.", nameof(height));
        if (width < 0)
            throw new ArgumentException("Ширина не може бути від'ємною.", nameof(width));
        if (height < 0)
            throw new ArgumentException("Висота не може бути від'ємною.", nameof(height));
    }
}
