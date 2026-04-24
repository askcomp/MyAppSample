namespace Patterns.Strategy;
public class NotificationService(Func<string, IMessageSender?> resolver)
{
    private readonly Func<string, IMessageSender?> _resolver = resolver;
    public string SendNotification(string providerName, string message)
    { 
        var sender = _resolver(providerName);
        if (sender != null)
        {
            sender.Send(message);
            return $"Notification sent via {providerName}";
        }
        return $"No strategy found for {providerName}";
    }
}
