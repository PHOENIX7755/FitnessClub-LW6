namespace LabApp.Models;

/// <summary>Прямокутник із заданими шириною та висотою.</summary>
public class Rectangle
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override string ToString() => $"{Width}x{Height}";
}
