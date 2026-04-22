using Chat.App.Services;
using ChatApp.Server.Handlers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DialogflowService>();
builder.Services.AddTransient<WebSocketHandler>();
builder.Services.AddControllers();

// HttpClient for internal REST calls
builder.Services.AddHttpClient("BotApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5039");
});
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(30)
});

app.MapControllers();

app.Map("/ws", async (HttpContext context,
                      WebSocketHandler wsHandler) =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        return;
    }

    var sessionId = Guid.NewGuid().ToString();
    var socket = await context.WebSockets.AcceptWebSocketAsync();
    await wsHandler.HandleAsync(socket, sessionId);
});

app.Run();