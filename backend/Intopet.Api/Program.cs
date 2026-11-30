using System.Security.Claims;
using System.Threading.RateLimiting;
using Intopet.Api.Data;
using Intopet.Api.Models;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Render gives the port in the PORT variable; locally we use 5080
var port = Environment.GetEnvironmentVariable("PORT") ?? "5080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MySQL / TiDB
var cs = builder.Configuration.GetConnectionString("Default")!;
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(cs, new MySqlServerVersion(new Version(8, 0, 36))));

var isDevelopment = builder.Environment.IsDevelopment();
if (!isDevelopment)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
        options.ForwardLimit = 1;
    });
}

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Intopet.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = isDevelopment
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.Cookie.SameSite = isDevelopment ? SameSiteMode.Lax : SameSiteMode.None;
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "Intopet.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = isDevelopment
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.Cookie.SameSite = isDevelopment ? SameSiteMode.Lax : SameSiteMode.None;
});
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.Configure<CodeRunnerOptions>(builder.Configuration.GetSection("CodeRunner"));
builder.Services.AddHttpClient<ICodeRunnerService, Judge0CodeRunner>(client =>
    client.Timeout = TimeSpan.FromSeconds(35));
builder.Services.Configure<SearchOptions>(builder.Configuration.GetSection("Search"));
builder.Services.AddHttpClient<IWebSearchService, TavilySearchService>(client =>
    client.Timeout = TimeSpan.FromSeconds(15));
builder.Services.AddScoped<ICodingChallengeService, CodingChallengeService>();
builder.Services.AddScoped<IMockTestService, MockTestService>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("password-reset", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromHours(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("compiler", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("challenge", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("mock-test", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("search", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// AI
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection("Ai"));
builder.Services.AddHttpClient<IAiService, AiService>(c => c.Timeout = TimeSpan.FromSeconds(90));
builder.Services.AddScoped<IChatService, ChatService>();

// CORS for React (set Cors__Origins__0 on the server for production)
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
              ?? new[] { "http://localhost:5173", "http://127.0.0.1:5173" };
builder.Services.AddCors(o => o.AddPolicy("web",
    p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseForwardedHeaders();

// Create tables on first run and add account ownership to existing chat databases.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await db.Database.ExecuteSqlRawAsync(
        "CREATE TABLE IF NOT EXISTS `app_users` (" +
        "`Id` int NOT NULL AUTO_INCREMENT," +
        "`Email` varchar(254) NOT NULL," +
        "`NormalizedEmail` varchar(254) NOT NULL," +
        "`PasswordHash` varchar(512) NOT NULL," +
        "`CreatedAt` datetime(6) NOT NULL," +
        "PRIMARY KEY (`Id`)," +
        "UNIQUE KEY `IX_app_users_NormalizedEmail` (`NormalizedEmail`)" +
        ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    await db.Database.ExecuteSqlRawAsync(
        "CREATE TABLE IF NOT EXISTS `password_reset_tokens` (" +
        "`Id` int NOT NULL AUTO_INCREMENT," +
        "`UserId` int NOT NULL," +
        "`TokenHash` varchar(64) NOT NULL," +
        "`CreatedAtUtc` datetime(6) NOT NULL," +
        "`ExpiresAtUtc` datetime(6) NOT NULL," +
        "PRIMARY KEY (`Id`)," +
        "UNIQUE KEY `IX_password_reset_tokens_TokenHash` (`TokenHash`)," +
        "KEY `IX_password_reset_tokens_UserId` (`UserId`)," +
        "CONSTRAINT `FK_password_reset_tokens_app_users_UserId` FOREIGN KEY (`UserId`) REFERENCES `app_users` (`Id`) ON DELETE CASCADE" +
        ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    await db.Database.ExecuteSqlRawAsync(
        "CREATE TABLE IF NOT EXISTS `mock_test_attempts` (" +
        "`Id` int NOT NULL AUTO_INCREMENT," +
        "`OwnerUserId` int NOT NULL," +
        "`TestId` varchar(80) NOT NULL," +
        "`QuestionIds` varchar(255) NOT NULL DEFAULT ''," +
        "`StartedAtUtc` datetime(6) NOT NULL," +
        "`SubmittedAtUtc` datetime(6) NULL," +
        "`Score` int NULL," +
        "`TimedOut` tinyint(1) NOT NULL," +
        "`AnswersJson` longtext NOT NULL," +
        "PRIMARY KEY (`Id`)," +
        "KEY `IX_mock_test_attempts_OwnerUserId_StartedAtUtc` (`OwnerUserId`, `StartedAtUtc`)," +
        "CONSTRAINT `FK_mock_test_attempts_app_users_OwnerUserId` FOREIGN KEY (`OwnerUserId`) REFERENCES `app_users` (`Id`) ON DELETE CASCADE" +
        ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    var questionIdsColumnCount = await db.Database.SqlQueryRaw<int>(
        "SELECT COUNT(*) AS `Value` FROM INFORMATION_SCHEMA.COLUMNS " +
        "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'mock_test_attempts' AND COLUMN_NAME = 'QuestionIds'")
        .SingleAsync();
    if (questionIdsColumnCount == 0)
        await db.Database.ExecuteSqlRawAsync(
            "ALTER TABLE `mock_test_attempts` ADD COLUMN `QuestionIds` varchar(255) NOT NULL DEFAULT '';");

    var ownerColumnCount = await db.Database.SqlQueryRaw<int>(
        "SELECT COUNT(*) AS `Value` FROM INFORMATION_SCHEMA.COLUMNS " +
        "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'chat_sessions' AND COLUMN_NAME = 'OwnerUserId'")
        .SingleAsync();
    if (ownerColumnCount == 0)
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE `chat_sessions` ADD COLUMN `OwnerUserId` int NULL;");

    var ownerIndexCount = await db.Database.SqlQueryRaw<int>(
        "SELECT COUNT(*) AS `Value` FROM INFORMATION_SCHEMA.STATISTICS " +
        "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'chat_sessions' AND INDEX_NAME = 'IX_chat_sessions_OwnerUserId'")
        .SingleAsync();
    if (ownerIndexCount == 0)
        await db.Database.ExecuteSqlRawAsync(
            "CREATE INDEX `IX_chat_sessions_OwnerUserId` ON `chat_sessions` (`OwnerUserId`);");
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("web");
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();
app.Run();
