using Intopet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Intopet.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ChatSession> Sessions => Set<ChatSession>();
    public DbSet<ChatMessage> Messages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<ChatSession>(e =>
        {
            e.ToTable("chat_sessions");
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Mode).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.UpdatedAt);
        });

        b.Entity<ChatMessage>(e =>
        {
            e.ToTable("chat_messages");
            e.Property(x => x.Role).HasMaxLength(20).IsRequired();
            e.Property(x => x.Content).HasColumnType("longtext").IsRequired();
            e.HasOne(x => x.Session).WithMany(s => s.Messages)
             .HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.SessionId);
        });
    }
}
