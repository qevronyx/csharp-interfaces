namespace Task1;

public class Array : ICalc
{
    private readonly int[] _items;

    public Array(params int[] items)
    {
        _items = [.. items];
    }

    public int Less(int valueToCompare)
    {
        int count = 0;
        foreach (int item in _items)
        {
            if (item < valueToCompare)
                count++;
        }
        return count;
    }

    public int Greater(int valueToCompare)
    {
        int count = 0;
        foreach (int item in _items)
        {
            if (item > valueToCompare)
                count++;
        }
        return count;
    }

    public override string ToString() => string.Join(", ", _items);
}
