using LabApp.Services;

namespace LabApp.Tests.Tests;

/// <summary>
/// Тести, написані за TDD для CurrencyConverter (варіант 14).
/// Кожна секція відповідає одному циклу Red → Green → Refactor.
/// </summary>
public class CurrencyConverterTests
{
    private readonly CurrencyConverter _converter = new();

    // ===== Цикл 1: базова конвертація =====

    [Fact]
    public void Convert_ValidAmountAndRate_ReturnsAmountMultipliedByRate()
    {
        // Arrange
        decimal amount = 100m, rate = 41.25m;

        // Act
        var result = _converter.Convert(amount, rate);

        // Assert
        Assert.Equal(4126m, result); // навмисно зламано для перевірки CI (ЛР6)
    }

    [Theory]
    [InlineData(0.0, 41.25, 0.0)]       // гранична: нульова сума
    [InlineData(1.0, 1.0, 1.0)]
    [InlineData(250.0, 0.5, 125.0)]
    public void Convert_VariousValues_ReturnsExpected(double amount, double rate, double expected)
    {
        // атрибути не підтримують decimal-літерали, тому дані передаються як double
        var result = _converter.Convert((decimal)amount, (decimal)rate);

        Assert.Equal((decimal)expected, result);
    }

    // ===== Цикл 2: валідація вхідних даних =====

    [Fact]
    public void Convert_NegativeAmount_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => _converter.Convert(-10m, 41m));
        Assert.Equal("amount", ex.ParamName);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.5)]
    public void Convert_NonPositiveRate_ThrowsArgumentException(double rate)
    {
        var ex = Assert.Throws<ArgumentException>(() => _converter.Convert(100m, (decimal)rate));
        Assert.Equal("rate", ex.ParamName);
    }

    // ===== Цикл 3: округлення до копійок =====

    [Theory]
    [InlineData(10.005, 1.0, 10.01)]     // середина округлюється «від нуля»
    [InlineData(3.0, 0.3333, 1.00)]
    [InlineData(12.345, 2.0, 24.69)]
    public void Convert_ResultWithManyDecimals_RoundsToTwoDigits(double amount, double rate, double expected)
    {
        var result = _converter.Convert((decimal)amount, (decimal)rate);

        Assert.Equal((decimal)expected, result);
    }

    // ===== Цикл 4: зворотна конвертація =====

    [Fact]
    public void ConvertBack_ValidAmountAndRate_ReturnsAmountDividedByRate()
    {
        var result = _converter.ConvertBack(1000m, 41.25m);

        Assert.Equal(24.24m, result);
    }

    [Fact]
    public void ConvertBack_ZeroRate_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _converter.ConvertBack(100m, 0m));
    }

    [Fact]
    public void ConvertBack_AfterConvert_ReturnsOriginalAmount()
    {
        var uah = _converter.Convert(100m, 41.25m);

        var usd = _converter.ConvertBack(uah, 41.25m);

        Assert.Equal(100m, usd);
    }
}
