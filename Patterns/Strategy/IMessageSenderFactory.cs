namespace Patterns.Strategy;

public interface IMessageSenderFactory
{
    IMessageSender? Get(string providerName);
}

public class MessageSenderFactory(IEnumerable<IMessageSender> senders) : IMessageSenderFactory
{
    private readonly Dictionary<string, IMessageSender> _map 
        = senders.ToDictionary
            (s => s.ProviderName,
            s => s,
            StringComparer.OrdinalIgnoreCase);

    public IMessageSender? Get(string providerName)
    {
        return _map.TryGetValue(providerName, out var sender) 
            ? sender : null;
    }
}