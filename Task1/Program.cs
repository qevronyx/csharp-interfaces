using System.Text;
using Task1;
using Array = Task1.Array;

Console.OutputEncoding = Encoding.UTF8;

Array array = new(5, -3, 8, 5, 12, 0, 7);
ICalc calc = array;

Console.WriteLine($"Масив: {array}");

int[] values = [5, -10, 100];
foreach (int value in values)
{
    Console.WriteLine($"Менших за {value}: {calc.Less(value)}, більших за {value}: {calc.Greater(value)}");
}
