namespace Chat.App.DTOs
{
    public class Bot
    {

        public record BotRequest(string Message, string SessionId);
        public record BotResponse
        {
            public string Reply { get; init; } = string.Empty;
            public string SessionId { get; init; } = string.Empty;
        }
    }
}
