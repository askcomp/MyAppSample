using Microsoft.Extensions.DependencyInjection;

namespace Patterns.Strategy;
public class NotificationService(IServiceProvider serviceProvider)
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public void SendNotification(string providerName, string message)
    { 
        var sender = _serviceProvider.GetRequiredKeyedService<IMessageSender>(providerName);
        sender?.Send(message);
    }
}
