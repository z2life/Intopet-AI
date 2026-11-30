using Intopet.Api.Data;
using Intopet.Api.DTOs;
using Intopet.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Intopet.Api.Services;

public class ChatService : IChatService
{
    private readonly AppDbContext _db;
    private readonly IAiService _ai;
    private readonly AiOptions _opt;

    public ChatService(AppDbContext db, IAiService ai, IOptions<AiOptions> opt)
    {
        _db = db;
        _ai = ai;
        _opt = opt.Value;
    }

    public async Task<ChatResponseDto> SendAsync(ChatRequestDto req, int ownerUserId, CancellationToken ct)
    {
        var mode = PromptCatalog.IsValid(req.Mode) ? req.Mode! : "general";

        // 1. find or create session
        ChatSession session;
        if (req.SessionId is int id)
        {
            session = await _db.Sessions.SingleOrDefaultAsync(s => s.Id == id && s.OwnerUserId == ownerUserId, ct)
                      ?? throw new KeyNotFoundException("Chat session not found.");
            session.Mode = mode;
        }
        else
        {
            session = new ChatSession { Mode = mode, OwnerUserId = ownerUserId };
            _db.Sessions.Add(session);
            await _db.SaveChangesAsync(ct);
        }

        // 2. save user message
        _db.Messages.Add(new ChatMessage { SessionId = session.Id, Role = "user", Content = req.Message.Trim() });
        if (session.Title == "New chat") session.Title = MakeTitle(req.Message);
        session.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        // 3. load recent history (last N messages)
        var history = await _db.Messages
            .Where(m => m.SessionId == session.Id)
            .OrderByDescending(m => m.Id)
            .Take(_opt.MaxHistory)
            .OrderBy(m => m.Id)
            .Select(m => new ChatTurn(m.Role, m.Content))
            .ToListAsync(ct);

        // 4. ask the AI
        var responseLanguage = req.Language == "ta" ? "ta" : "en";
        var reply = await _ai.GetReplyAsync(PromptCatalog.GetSystemPrompt(mode, responseLanguage), history, ct);

        // 5. save assistant reply
        var botMsg = new ChatMessage { SessionId = session.Id, Role = "assistant", Content = reply };
        _db.Messages.Add(botMsg);
        session.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return new ChatResponseDto(session.Id, session.Title,
            new MessageDto(botMsg.Id, botMsg.Role, botMsg.Content, botMsg.CreatedAt));
    }

    public async Task<IReadOnlyList<SessionDto>> GetSessionsAsync(int ownerUserId, CancellationToken ct) =>
        await _db.Sessions.Where(s => s.OwnerUserId == ownerUserId).OrderByDescending(s => s.UpdatedAt)
            .Select(s => new SessionDto(s.Id, s.Title, s.Mode, s.UpdatedAt))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<MessageDto>> GetMessagesAsync(int sessionId, int ownerUserId, CancellationToken ct) =>
        await _db.Messages.Where(m => m.SessionId == sessionId && m.Session!.OwnerUserId == ownerUserId).OrderBy(m => m.Id)
            .Select(m => new MessageDto(m.Id, m.Role, m.Content, m.CreatedAt))
            .ToListAsync(ct);

    public async Task<bool> DeleteSessionAsync(int sessionId, int ownerUserId, CancellationToken ct)
    {
        var s = await _db.Sessions.SingleOrDefaultAsync(s => s.Id == sessionId && s.OwnerUserId == ownerUserId, ct);
        if (s is null) return false;
        _db.Sessions.Remove(s);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static string MakeTitle(string text)
    {
        var t = text.Trim().ReplaceLineEndings(" ");
        return t.Length <= 50 ? t : t[..50] + "…";
    }
}
