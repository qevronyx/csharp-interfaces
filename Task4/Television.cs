namespace Task4;

public class Television : IRemoteControl
{
    private const int MaxChannel = 100;

    private bool _isOn;
    private int _channel = 1;

    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine($"Телевізор увімкнено, канал {_channel}");
    }

    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine("Телевізор вимкнено");
    }

    public void SetChannel(int channel)
    {
        if (!_isOn)
        {
            Console.WriteLine("Телевізор вимкнено, спочатку увімкніть його");
            return;
        }

        if (channel < 1 || channel > MaxChannel)
        {
            Console.WriteLine($"Телевізор: каналу {channel} не існує, доступні 1–{MaxChannel}");
            return;
        }

        _channel = channel;
        Console.WriteLine($"Телевізор: вибрано канал {_channel}");
    }
}
