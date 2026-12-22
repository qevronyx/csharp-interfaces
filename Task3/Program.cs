using System.Text;
using Task3;
using Array = Task3.Array;

Console.OutputEncoding = Encoding.UTF8;

Array array = new(5, 3, 5, 8, 3, 5, 1);
ICalc2 calc = array;

Console.WriteLine($"Масив: {array}");
Console.WriteLine($"Унікальних значень: {calc.CountDistinct()}");

int[] values = [5, 3, 10];
foreach (int value in values)
{
    Console.WriteLine($"Елементів, рівних {value}: {calc.EqualToValue(value)}");
}
