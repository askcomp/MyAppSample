using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Patterns.Strategy;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddTransient<IMessageSender, SmsSender>();
builder.Services.AddTransient<IMessageSender, EmailSender>();

builder.Services.AddTransient<IMessageSenderFactory, MessageSenderFactory>();
builder.Services.AddTransient<NotificationService>();

var app = builder.Build();

var context = app.Services.GetRequiredService<NotificationService>();
context.SendNotification("SMS", "Your order has been confirmed");
context.SendNotification("EMAIL", "Welcome to our service");

