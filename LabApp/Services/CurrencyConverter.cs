namespace LabApp.Services;

/// <summary>
/// Варіант 14 (9 + 5). CurrencyConverter — конвертація валют.
/// Розроблено за TDD (Red → Green → Refactor), 4 цикли.
/// </summary>
public class CurrencyConverter
{
    private const int Decimals = 2;

    /// <summary>Конвертує суму за курсом: amount * rate, округлення до копійок.</summary>
    public decimal Convert(decimal amount, decimal rate)
    {
        EnsureValid(amount, rate);
        return RoundMoney(amount * rate);
    }

    /// <summary>Зворотна конвертація: amount / rate, округлення до копійок.</summary>
    public decimal ConvertBack(decimal amount, decimal rate)
    {
        EnsureValid(amount, rate);
        return RoundMoney(amount / rate);
    }

    private static void EnsureValid(decimal amount, decimal rate)
    {
        if (amount < 0)
            throw new ArgumentException("Сума не може бути від'ємною.", nameof(amount));
        if (rate <= 0)
            throw new ArgumentException("Курс має бути більшим за нуль.", nameof(rate));
    }

    private static decimal RoundMoney(decimal value) =>
        Math.Round(value, Decimals, MidpointRounding.AwayFromZero);
}
