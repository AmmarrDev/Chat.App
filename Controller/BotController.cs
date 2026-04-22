using Chat.App.DTOs;
using Chat.App.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace ChatApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BotController : ControllerBase
{
    private readonly DialogflowService _dialogflow;
    private readonly ILogger<BotController> _logger;

    public BotController(DialogflowService dialogflow,
                         ILogger<BotController> logger)
    {
        _dialogflow = dialogflow;
        _logger = logger;
    }

    [HttpPost("message")]
    public async Task<IActionResult> SendMessage([FromBody] Bot.BotRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { error = "Message cannot be empty" });

        try
        {
            _logger.LogInformation("[REST] SessionId: {S} | Message: {M}",
                request.SessionId, request.Message);

            var reply = await _dialogflow.DetectIntentAsync(
                request.SessionId, request.Message);

            _logger.LogInformation("[REST] Bot Reply: {R}", reply);

            return Ok(new Bot.BotResponse
            {
                Reply = reply,
                SessionId = request.SessionId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Dialogflow");
            return StatusCode(500, new { error = "Dialogflow error: " + ex.Message });
        }
    }
}
