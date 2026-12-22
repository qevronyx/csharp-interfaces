namespace Task4;

public class Radio : IRemoteControl
{
    private const int MaxChannel = 20;

    private bool _isOn;
    private int _channel = 1;

    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine($"Радіо увімкнено, станція {_channel}");
    }

    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine("Радіо вимкнено");
    }

    public void SetChannel(int channel)
    {
        if (!_isOn)
        {
            Console.WriteLine("Радіо вимкнено, спочатку увімкніть його");
            return;
        }

        if (channel < 1 || channel > MaxChannel)
        {
            Console.WriteLine($"Радіо: станції {channel} не існує, доступні 1–{MaxChannel}");
            return;
        }

        _channel = channel;
        Console.WriteLine($"Радіо: вибрано станцію {_channel}");
    }
}
