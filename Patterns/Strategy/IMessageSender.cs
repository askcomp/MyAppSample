namespace Patterns.Strategy;
public interface IMessageSender
{
    string ProviderName { get; }
    void Send(string message);
}

public class SmsSender : IMessageSender
{
    public string ProviderName => "SMS";

    public void Send(string message) => Console.WriteLine($"[SMS] {message}");
}

public class EmailSender : IMessageSender
{
    public string ProviderName => "EMAIL";

    public void Send(string message) => Console.WriteLine($"[EMAIL] {message}");
}


