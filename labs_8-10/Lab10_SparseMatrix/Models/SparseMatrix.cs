namespace SparseMatrix.Models;
public sealed record MatrixEntry(int Row, int Column, double Value);
public sealed class SparseMatrix : IEquatable<SparseMatrix>
{
    private readonly Dictionary<(int Row, int Column), double> _data = new();
    public int Rows { get; }
    public int Columns { get; }
    public int NonZeroCount => _data.Count;
    public IEnumerable<MatrixEntry> Entries => _data.OrderBy(x => x.Key.Row).ThenBy(x => x.Key.Column)
        .Select(x => new MatrixEntry(x.Key.Row, x.Key.Column, x.Value));
    public SparseMatrix(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0) throw new ArgumentOutOfRangeException(nameof(rows), "Розміри мають бути додатними.");
        Rows = rows; Columns = columns;
    }
    public double this[int row, int column]
    {
        get { Validate(row, column); return _data.GetValueOrDefault((row, column)); }
        set
        {
            Validate(row, column);
            if (!double.IsFinite(value)) throw new ArgumentException("Елемент має бути скінченним числом.");
            if (value == 0) _data.Remove((row, column));
            else _data[(row, column)] = value;
        }
    }
    private void Validate(int row, int column)
    {
        if (row < 0 || row >= Rows) throw new ArgumentOutOfRangeException(nameof(row));
        if (column < 0 || column >= Columns) throw new ArgumentOutOfRangeException(nameof(column));
    }
    private static void SameShape(SparseMatrix a, SparseMatrix b)
    {
        if (a.Rows != b.Rows || a.Columns != b.Columns) throw new ArgumentException("Розміри матриць не збігаються.");
    }
    public static SparseMatrix operator +(SparseMatrix left, SparseMatrix right)
    {
        SameShape(left, right);
        SparseMatrix result = new(left.Rows, left.Columns);
        foreach (var e in left.Entries) result[e.Row, e.Column] = e.Value;
        foreach (var e in right.Entries) result[e.Row, e.Column] += e.Value;
        return result;
    }
    public static SparseMatrix operator *(SparseMatrix left, double factor)
    {
        SparseMatrix result = new(left.Rows, left.Columns);
        foreach (var e in left.Entries) result[e.Row, e.Column] = e.Value * factor;
        return result;
    }
    public static SparseMatrix operator *(double factor, SparseMatrix right) => right * factor;
    public static SparseMatrix operator *(SparseMatrix left, SparseMatrix right)
    {
        if (left.Columns != right.Rows) throw new ArgumentException("Кількість стовпців A має дорівнювати кількості рядків B.");
        SparseMatrix result = new(left.Rows, right.Columns);
        var rhsByRow = right.Entries.GroupBy(e => e.Row).ToDictionary(g => g.Key, g => g.ToArray());
        foreach (var entry in left.Entries)
            if (rhsByRow.TryGetValue(entry.Column, out var matches))
                foreach (var other in matches) result[entry.Row, other.Column] += entry.Value * other.Value;
        return result;
    }
    public double[] MultiplyVector(double[] vector)
    {
        if (vector.Length != Columns) throw new ArgumentException("Неправильна довжина вектора.");
        var result = new double[Rows];
        foreach (var e in Entries) result[e.Row] += e.Value * vector[e.Column];
        return result;
    }
    public SparseMatrix Transpose()
    {
        SparseMatrix result = new(Columns, Rows);
        foreach (var e in Entries) result[e.Column, e.Row] = e.Value;
        return result;
    }
    public bool Equals(SparseMatrix? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null || Rows != other.Rows || Columns != other.Columns || NonZeroCount != other.NonZeroCount) return false;
        return _data.All(x => other._data.TryGetValue(x.Key, out double value) && value.Equals(x.Value));
    }
    public override bool Equals(object? obj) => Equals(obj as SparseMatrix);
    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(Rows); hash.Add(Columns);
        foreach (var e in Entries) { hash.Add(e.Row); hash.Add(e.Column); hash.Add(e.Value); }
        return hash.ToHashCode();
    }
    public static bool operator ==(SparseMatrix? left, SparseMatrix? right) => Equals(left, right);
    public static bool operator !=(SparseMatrix? left, SparseMatrix? right) => !Equals(left, right);
    public override string ToString() => $"Матриця {Rows}×{Columns}; ненульових елементів: {NonZeroCount}";
}
