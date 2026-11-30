using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using Intopet.Api.Data;
using Intopet.Api.DTOs;
using Intopet.Api.Models;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Intopet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AutoValidateAntiforgeryToken]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<AppUser> _passwordHasher;
    private readonly IEmailSender _emailSender;
    private readonly EmailOptions _emailOptions;

    public AuthController(
        AppDbContext db,
        IPasswordHasher<AppUser> passwordHasher,
        IEmailSender emailSender,
        IOptions<EmailOptions> emailOptions)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _emailSender = emailSender;
        _emailOptions = emailOptions.Value;
    }

    [HttpGet("csrf")]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public ActionResult<CsrfTokenDto> GetCsrfToken([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new CsrfTokenDto(tokens.RequestToken!));
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<AuthUserDto> Me() =>
        Ok(new AuthUserDto(User.FindFirstValue(ClaimTypes.Email)!));

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthUserDto>> Register(RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();
        if (await _db.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail, ct))
            return Conflict(new { error = "An account with that email already exists." });

        var user = new AppUser { Email = email, NormalizedEmail = normalizedEmail };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            if (await _db.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail, ct))
                return Conflict(new { error = "An account with that email already exists." });
            throw;
        }

        await SignInAsync(user);
        return Ok(new AuthUserDto(user.Email));
    }

    [HttpPost("password-reset/request")]
    [AllowAnonymous]
    [EnableRateLimiting("password-reset")]
    public async Task<IActionResult> RequestPasswordReset(PasswordResetRequestDto request, CancellationToken ct)
    {
        if (!_emailSender.IsConfigured)
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { error = "Password reset email is not configured on the server." });

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);
        if (user is null)
            return Accepted(new { message = "If the email matches an account, reset instructions will be sent." });

        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        var oldTokens = await _db.PasswordResetTokens.Where(t => t.UserId == user.Id).ToListAsync(ct);
        _db.PasswordResetTokens.RemoveRange(oldTokens);
        _db.PasswordResetTokens.Add(new PasswordResetToken
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(30)
        });
        await _db.SaveChangesAsync(ct);

        var resetUrl = $"{_emailOptions.FrontendUrl.TrimEnd('/')}/?resetToken={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(user.Email)}";
        await _emailSender.SendPasswordResetAsync(user.Email, resetUrl, ct);
        return Accepted(new { message = "If the email matches an account, reset instructions will be sent." });
    }

    [HttpPost("password-reset/complete")]
    [AllowAnonymous]
    [EnableRateLimiting("password-reset")]
    public async Task<IActionResult> CompletePasswordReset(PasswordResetCompleteDto request, CancellationToken ct)
    {
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Token)));
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var reset = await _db.PasswordResetTokens
            .Include(t => t.User)
            .SingleOrDefaultAsync(t =>
                t.TokenHash == tokenHash &&
                t.User.NormalizedEmail == normalizedEmail &&
                t.ExpiresAtUtc > DateTime.UtcNow, ct);
        if (reset is null)
            return BadRequest(new { error = "This password reset link is invalid or expired." });

        reset.User.PasswordHash = _passwordHasher.HashPassword(reset.User, request.NewPassword);
        var userTokens = await _db.PasswordResetTokens.Where(t => t.UserId == reset.UserId).ToListAsync(ct);
        _db.PasswordResetTokens.RemoveRange(userTokens);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<ActionResult<AuthUserDto>> Login(LoginRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);
        if (user is null)
            return Unauthorized(new { error = "Email or password is incorrect." });

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
            return Unauthorized(new { error = "Email or password is incorrect." });
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _db.SaveChangesAsync(ct);
        }

        await SignInAsync(user);
        return Ok(new AuthUserDto(user.Email));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    private Task SignInAsync(AppUser user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Email, user.Email)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true, AllowRefresh = true });
    }
}
