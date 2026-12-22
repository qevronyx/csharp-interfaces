using System.Text;
using Task2;
using Array = Task2.Array;

Console.OutputEncoding = Encoding.UTF8;

Array array = new(5, -3, 8, 14, 0, 7, -6);
IOutput2 output = array;

Console.WriteLine($"Масив: {array}");
output.ShowEven();
output.ShowOdd();
