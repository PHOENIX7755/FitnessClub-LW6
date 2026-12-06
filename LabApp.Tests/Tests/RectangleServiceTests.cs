using LabApp.Models;
using LabApp.Services;

namespace LabApp.Tests.Tests;

public class RectangleServiceTests
{
    private readonly RectangleService _service = new();

    // ---------- [Fact]: поодинокі сценарії ----------

    [Fact]
    public void GetArea_ValidSides_ReturnsProduct()
    {
        // Arrange
        double width = 3, height = 4;

        // Act
        var area = _service.GetArea(width, height);

        // Assert (Equality)
        Assert.Equal(12.0, area);
        Assert.NotEqual(7.0, area);
    }

    [Fact]
    public void IsSquare_EqualSides_ReturnsTrue()
    {
        // Arrange / Act
        var result = _service.IsSquare(5, 5);

        // Assert (Boolean)
        Assert.True(result);
    }

    [Fact]
    public void IsSquare_DifferentSides_ReturnsFalse()
    {
        var result = _service.IsSquare(5, 6);

        Assert.False(result);
    }

    [Fact]
    public void IsSquare_ZeroSides_ReturnsFalse()
    {
        // Гранична умова: вироджений прямокутник 0x0 не вважається квадратом
        var result = _service.IsSquare(0, 0);

        Assert.False(result);
    }

    [Fact]
    public void GetArea_NegativeWidth_ThrowsArgumentException()
    {
        // Arrange
        double width = -1, height = 4;

        // Act + Assert (Exceptions)
        var ex = Assert.Throws<ArgumentException>(() => _service.GetArea(width, height));
        Assert.Equal("width", ex.ParamName);
        Assert.Contains("від'ємною", ex.Message);
    }

    [Fact]
    public void GetPerimeter_NegativeHeight_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => _service.GetPerimeter(2, -0.5));

        Assert.Equal("height", ex.ParamName);
    }

    [Fact]
    public void FindLargest_NullCollection_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _service.FindLargest(null!));
    }

    [Fact]
    public void FindLargest_ListOfRectangles_ReturnsSameInstanceWithMaxArea()
    {
        // Arrange
        var small = new Rectangle(1, 2);
        var big = new Rectangle(3, 4);
        var square = new Rectangle(2, 2);
        var list = new List<Rectangle> { small, big, square };

        // Act
        var result = _service.FindLargest(list);

        // Assert (References)
        Assert.NotNull(result);
        Assert.Same(big, result);        // повертається той самий об'єкт зі списку
        Assert.NotSame(small, result);
        Assert.NotSame(new Rectangle(3, 4), result); // рівні розміри, але інший об'єкт
    }

    [Fact]
    public void FindLargest_EmptyList_ReturnsNull()
    {
        var result = _service.FindLargest(new List<Rectangle>());

        Assert.Null(result);
    }

    [Fact]
    public void Describe_Rectangle_ReturnsFormattedString()
    {
        // Act
        var text = _service.Describe(3, 4);

        // Assert (Strings)
        Assert.StartsWith("Rectangle", text);
        Assert.Contains("area=12", text);
        Assert.EndsWith("perimeter=14", text);
        Assert.Matches(@"^Rectangle \d+x\d+: area=\d+, perimeter=\d+$", text);
    }

    [Fact]
    public void Describe_Square_StartsWithSquare()
    {
        var text = _service.Describe(2.5, 2.5);

        Assert.StartsWith("Square", text);
        Assert.Contains("2.5x2.5", text);
        Assert.DoesNotContain("Rectangle", text);
    }

    [Fact]
    public void GetArea_RealisticRoom_IsInExpectedRange()
    {
        // Кімната 4.2 x 3.6 м має площу ~15 м²
        var area = _service.GetArea(4.2, 3.6);

        // Assert (Ranges)
        Assert.InRange(area, 15.0, 15.2);
        Assert.NotInRange(area, 0.0, 10.0);
    }

    // ---------- [Theory] + [InlineData] ----------

    [Theory]
    [InlineData(3.0, 4.0, 12.0)]
    [InlineData(5.0, 5.0, 25.0)]
    [InlineData(0.0, 10.0, 0.0)]        // гранична: нульова сторона
    [InlineData(2.5, 4.0, 10.0)]
    [InlineData(1000000.0, 1000.0, 1000000000.0)]
    public void GetArea_VariousSides_ReturnsExpected(double width, double height, double expected)
    {
        var area = _service.GetArea(width, height);

        Assert.Equal(expected, area, precision: 6);
    }

    [Theory]
    [InlineData(-1.0, 5.0)]
    [InlineData(5.0, -1.0)]
    [InlineData(-3.0, -3.0)]
    [InlineData(double.NaN, 2.0)]
    [InlineData(2.0, double.PositiveInfinity)]
    public void GetArea_InvalidSides_ThrowsArgumentException(double width, double height)
    {
        Assert.Throws<ArgumentException>(() => _service.GetArea(width, height));
    }

    // ---------- [Theory] + [MemberData] ----------

    public static IEnumerable<object[]> SquareCases => new List<object[]>
    {
        new object[] { 1.0, 1.0, true },
        new object[] { 7.5, 7.5, true },
        new object[] { 2.0, 3.0, false },
        new object[] { 10.0, 0.0, false },
        new object[] { 0.0, 0.0, false },
    };

    [Theory]
    [MemberData(nameof(SquareCases))]
    public void IsSquare_MemberData_ReturnsExpected(double width, double height, bool expected)
    {
        var result = _service.IsSquare(width, height);

        Assert.Equal(expected, result);
    }

    public static IEnumerable<object[]> GetLargestCases()
    {
        var a = new Rectangle(1, 1);
        var b = new Rectangle(10, 1);
        var c = new Rectangle(3, 3);
        yield return new object[] { new List<Rectangle> { a, b, c }, 10.0 };
        yield return new object[] { new List<Rectangle> { a }, 1.0 };
        yield return new object[] { new List<Rectangle> { c, a }, 9.0 };
    }

    [Theory]
    [MemberData(nameof(GetLargestCases))]
    public void FindLargest_MemberData_ReturnsRectangleWithMaxArea(List<Rectangle> list, double expectedArea)
    {
        var result = _service.FindLargest(list);

        Assert.NotNull(result);
        Assert.Contains(result!, list);
        Assert.Equal(expectedArea, result!.Width * result.Height);
    }

    // ---------- [Theory] + [ClassData] ----------

    [Theory]
    [ClassData(typeof(RectanglePerimeterTestData))]
    public void GetPerimeter_ClassData_ReturnsExpected(double width, double height, double expected)
    {
        var perimeter = _service.GetPerimeter(width, height);

        Assert.Equal(expected, perimeter, precision: 6);
    }
}
