using System.Security.Claims;
using Intopet.Api.DTOs;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Intopet.Api.Controllers;

[ApiController]
[Authorize]
[AutoValidateAntiforgeryToken]
[Route("api/[controller]")]
public class SessionsController : ControllerBase
{
    private readonly IChatService _chat;
    public SessionsController(IChatService chat) => _chat = chat;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SessionDto>>> List(CancellationToken ct) =>
        Ok(await _chat.GetSessionsAsync(GetUserId(), ct));

    [HttpGet("{id:int}/messages")]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> Messages(int id, CancellationToken ct) =>
        Ok(await _chat.GetMessagesAsync(id, GetUserId(), ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await _chat.DeleteSessionAsync(id, GetUserId(), ct) ? NoContent() : NotFound();

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
