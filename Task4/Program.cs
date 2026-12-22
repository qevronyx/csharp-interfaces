using System.Text;
using Task4;

Console.OutputEncoding = Encoding.UTF8;

List<IRemoteControl> devices = [new Television(), new Radio()];

foreach (IRemoteControl device in devices)
{
    device.SetChannel(5);
    device.TurnOn();
    device.SetChannel(5);
    device.SetChannel(500);
    device.TurnOff();
    Console.WriteLine();
}
