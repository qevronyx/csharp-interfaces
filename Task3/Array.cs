namespace Task3;

public class Array : ICalc2
{
    private readonly int[] _items;

    public Array(params int[] items)
    {
        _items = [.. items];
    }

    public int CountDistinct()
    {
        HashSet<int> distinct = new(_items);
        return distinct.Count;
    }

    public int EqualToValue(int valueToCompare)
    {
        int count = 0;
        foreach (int item in _items)
        {
            if (item == valueToCompare)
                count++;
        }
        return count;
    }

    public override string ToString() => string.Join(", ", _items);
}
