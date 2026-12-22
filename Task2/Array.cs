namespace Task2;

public class Array : IOutput2
{
    private readonly int[] _items;

    public Array(params int[] items)
    {
        _items = [.. items];
    }

    public void ShowEven()
    {
        Console.Write("Парні:");
        foreach (int item in _items)
        {
            if (item % 2 == 0)
                Console.Write($" {item}");
        }
        Console.WriteLine();
    }

    public void ShowOdd()
    {
        Console.Write("Непарні:");
        foreach (int item in _items)
        {
            if (item % 2 != 0)
                Console.Write($" {item}");
        }
        Console.WriteLine();
    }

    public override string ToString() => string.Join(", ", _items);
}
