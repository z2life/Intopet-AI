using Intopet.Api.DTOs;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Intopet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chat;
    public ChatController(IChatService chat) => _chat = chat;

    [HttpPost]
    public async Task<ActionResult<ChatResponseDto>> Send([FromBody] ChatRequestDto request, CancellationToken ct)
    {
        try
        {
            return Ok(await _chat.SendAsync(request, ct));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { error = "Cannot reach the AI provider. Check your internet or Ai:BaseUrl." });
        }
    }
}
