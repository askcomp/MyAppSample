using Microsoft.Extensions.DependencyInjection;

namespace Patterns.Strategy;
public class NotificationService(Func<string, IMessageSender?> resolver)
{
    private readonly Func<string, IMessageSender?> _resolver = resolver;

    public void SendNotification(string providerName, string message)
    { 
        var sender = _resolver(providerName);
        sender?.Send(message);
    }
}