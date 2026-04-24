namespace Patterns.Strategy;
public class NotificationService(IEnumerable<IMessageSender> strategies)
{
    private readonly Dictionary<string, IMessageSender> _strategies 
        = strategies.ToDictionary(s => s.ProviderName, s => s);

    public string SendNotification(string providerName, string message)
    { 
        if (_strategies.TryGetValue(providerName, out var sender))
        {
            sender.Send(message);
            return $"Notification sent via {providerName}";
        }
        return $"No strategy found for {providerName}";
    }
}
