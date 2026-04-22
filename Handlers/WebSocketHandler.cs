using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ChatApp.Server.Handlers;

public class WebSocketHandler
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WebSocketHandler> _logger;
    private readonly IConfiguration _config;

    public WebSocketHandler(IHttpClientFactory httpClientFactory,
                            ILogger<WebSocketHandler> logger,
                            IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _config = config;
    }

    public async Task HandleAsync(WebSocket socket, string sessionId)
    {
        var buffer = new byte[1024 * 4];

        try
        {
            while (socket.State == WebSocketState.Open)
            {
                var result = await socket.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await socket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closed by client",
                        CancellationToken.None);
                    break;
                }

                var userMessage = Encoding.UTF8.GetString(buffer, 0, result.Count);
                _logger.LogInformation("[WS] Session {S} | User: {M}", sessionId, userMessage);

                var botReply = await CallBotApiAsync(sessionId, userMessage);
                _logger.LogInformation("[WS] Session {S} | Bot: {R}", sessionId, botReply);

                var replyBytes = Encoding.UTF8.GetBytes(botReply);
                await socket.SendAsync(
                    new ArraySegment<byte>(replyBytes),
                    WebSocketMessageType.Text,
                    endOfMessage: true,
                    CancellationToken.None);
            }
        }
        catch (WebSocketException ex)
        {
            _logger.LogError(ex, "WebSocket error on session {S}", sessionId);
        }
    }

    private async Task<string> CallBotApiAsync(string sessionId, string message)
    {
        try
        {
            // dotnet dev-certs https --trust
            var client = _httpClientFactory.CreateClient("BotApi");

            var payload = new { message, sessionId };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/bot/message", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var parsed = JsonSerializer.Deserialize<JsonElement>(responseJson);

            return parsed.GetProperty("reply").GetString() ?? "Sorry, no response.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "REST API call failed");
            return "Sorry, something went wrong. Please try again.";
        }
    }
}