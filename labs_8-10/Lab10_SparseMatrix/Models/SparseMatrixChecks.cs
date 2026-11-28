namespace SparseMatrix.Models;
public static class SparseMatrixChecks
{
    public static string Run()
    {
        int passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException($"Тест не пройдено: {name}");
            passed++;
        }
        SparseMatrix a = new(2, 2);
        a[0, 0] = 2;
        Check(a[1, 1] == 0 && a.NonZeroCount == 1, "нуль за замовчуванням");
        a[0, 0] = 0;
        Check(a.NonZeroCount == 0, "вилучення нуля");
        a[0, 1] = 3;
        SparseMatrix b = new(2, 2);
        b[0, 1] = -3;
        Check((a + b).NonZeroCount == 0, "сума із взаємним знищенням");
        Check((a * 2)[0, 1] == 6, "скаляр");
        Check(a.Transpose()[1, 0] == 3, "транспонування");
        Check(a.MultiplyVector(new[] { 2.0, 4.0 })[0] == 12, "вектор");
        bool mismatch = false;
        try { var invalid = a + new SparseMatrix(1, 2); }
        catch (ArgumentException) { mismatch = true; }
        Check(mismatch, "розміри");
        Check(a == a.Transpose().Transpose(), "рівність");
        return $"Усі {passed} тестів пройдено.";
    }
}
