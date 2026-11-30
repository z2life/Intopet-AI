namespace Intopet.Api.Models;

public class ChatSession
{
    public int Id { get; set; }
    public string Title { get; set; } = "New chat";
    public string Mode { get; set; } = "general";
    public int? OwnerUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public List<ChatMessage> Messages { get; set; } = new();
}
