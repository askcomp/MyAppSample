using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Patterns.Strategy;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddKeyedTransient<IMessageSender, SmsSender>("SMS");
builder.Services.AddKeyedTransient<IMessageSender, EmailSender>("EMAIL");

builder.Services.AddTransient<Func<string, IMessageSender>>(sp =>
{
    return key =>
        sp.GetRequiredKeyedService<IMessageSender>(key);
});


builder.Services.AddTransient<NotificationService>();

var app = builder.Build();

var context = app.Services.GetRequiredService<NotificationService>();
context.SendNotification("SMS", "Your order has been confirmed");
context.SendNotification("EMAIL", "Welcome to our service");

