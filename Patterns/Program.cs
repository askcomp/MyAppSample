using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Patterns.Strategy;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddKeyedTransient<IMessageSender, SmsSender>("SMS");
builder.Services.AddKeyedTransient<IMessageSender, EmailSender>("EMAIL");

builder.Services.AddSingleton<Func<string, IMessageSender?>>(sp =>
{ 
    var senders = sp.GetServices<IMessageSender>();
    var map = senders.ToDictionary
        (s => s.ProviderName);


    return provider =>
    {
        map.TryGetValue(provider, out var sender);
        return sender;
    };
});

builder.Services.AddTransient<NotificationService>();

var app = builder.Build();

var context = app.Services.GetRequiredService<NotificationService>();
context.SendNotification("SMS", "Your order has been confirmed");
context.SendNotification("EMAIL", "Welcome to our service");

