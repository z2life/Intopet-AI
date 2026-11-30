using Intopet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Intopet.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ChatSession> Sessions => Set<ChatSession>();
    public DbSet<ChatMessage> Messages => Set<ChatMessage>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<MockTestAttempt> MockTestAttempts => Set<MockTestAttempt>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>(e =>
        {
            e.ToTable("app_users");
            e.Property(x => x.Email).HasMaxLength(254).IsRequired();
            e.Property(x => x.NormalizedEmail).HasMaxLength(254).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            e.HasIndex(x => x.NormalizedEmail).IsUnique().HasDatabaseName("IX_app_users_NormalizedEmail");
        });

        b.Entity<PasswordResetToken>(e =>
        {
            e.ToTable("password_reset_tokens");
            e.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasIndex(x => x.UserId);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ChatSession>(e =>
        {
            e.ToTable("chat_sessions");
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Mode).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.UpdatedAt);
            e.HasIndex(x => x.OwnerUserId).HasDatabaseName("IX_chat_sessions_OwnerUserId");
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

        b.Entity<MockTestAttempt>(e =>
        {
            e.ToTable("mock_test_attempts");
            e.Property(x => x.TestId).HasMaxLength(80).IsRequired();
            e.Property(x => x.QuestionIds).HasMaxLength(255).IsRequired();
            e.Property(x => x.AnswersJson).HasColumnType("longtext").IsRequired();
            e.HasIndex(x => new { x.OwnerUserId, x.StartedAtUtc });
            e.HasOne(x => x.OwnerUser).WithMany().HasForeignKey(x => x.OwnerUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
