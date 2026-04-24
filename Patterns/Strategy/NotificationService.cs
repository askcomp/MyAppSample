namespace Patterns.Strategy;
public class NotificationService(IMessageSenderFactory factory)
{
    private readonly IMessageSenderFactory _factory = factory;
    public string SendNotification(string providerName, string message)
    { 
        var sender = _factory.Get(providerName);
        if (sender != null)
        {
            sender.Send(message);
            return $"Notification sent via {providerName}";
        }
        return $"No strategy found for {providerName}";
    }
}
