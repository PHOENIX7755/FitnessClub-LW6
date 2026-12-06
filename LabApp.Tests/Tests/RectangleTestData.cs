using System.Collections;

namespace LabApp.Tests.Tests;

/// <summary>
/// Дані для [ClassData]: ширина, висота, очікуваний периметр.
/// </summary>
public class RectanglePerimeterTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] { 3.0, 4.0, 14.0 };   // звичайний прямокутник
        yield return new object[] { 5.0, 5.0, 20.0 };   // квадрат
        yield return new object[] { 0.0, 7.0, 14.0 };   // гранична: нульова ширина
        yield return new object[] { 0.0, 0.0, 0.0 };    // гранична: обидві сторони 0
        yield return new object[] { 1.5, 2.5, 8.0 };    // дробові значення
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
