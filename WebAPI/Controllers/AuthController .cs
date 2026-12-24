using System.Net;
using System.Security.Claims;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IJwtTokenService tokenService,
    ApplicationDbContext db) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new AppUser { UserName = dto.Email, Email = dto.Email, FullName = dto.FullName };
        // аккаунт и роль сохраняются вместе или не сохраняются совсем
        await using var transaction = await db.Database.BeginTransactionAsync();

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return Error(result);

        var roleResult = await userManager.AddToRoleAsync(user, "Customer");
        if (!roleResult.Succeeded)
            return Error(roleResult);

        await transaction.CommitAsync();
        return Ok(new { message = "Регистрация прошла успешно" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null)
            return Unauthorized(new ApiResponse<string>(HttpStatusCode.Unauthorized, "Неверный email или пароль"));

        var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, true);
        if (result.IsLockedOut)
            return StatusCode(423, new ApiResponse<string>(HttpStatusCode.Locked, "Аккаунт заблокирован. Попробуйте позже."));

        if (!result.Succeeded)
            return Unauthorized(new ApiResponse<string>(HttpStatusCode.Unauthorized, "Неверный email или пароль"));

        return Ok(await tokenService.GenerateToken(user.Id));
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Вы вышли из системы. Удалите токен на клиенте." });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is not null)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            db.Emails.Add(new EmailMessage
            {
                To = dto.Email,
                Subject = "Сброс пароля",
                Body = $"<p>UserId: {user.Id}</p><p>Token: {token}</p>"
            });
            await db.SaveChangesAsync();
        }

        return Ok(new { message = "Если такой email есть, письмо отправлено" });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var user = await userManager.FindByIdAsync(dto.UserId);
        if (user is null)
            return BadRequest(new ApiResponse<string>(HttpStatusCode.BadRequest, "Неверный запрос"));

        var result = await userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        if (!result.Succeeded)
            return Error(result);

        return Ok(new { message = "Пароль изменён" });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRole(
        AssignRoleDto dto,
        [FromServices] RoleManager<IdentityRole> roleManager)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await roleManager.RoleExistsAsync(dto.Role))
            return BadRequest(new ApiResponse<string>(HttpStatusCode.BadRequest, "Пользователь или роль не найдены"));

        var result = await userManager.AddToRoleAsync(user, dto.Role);
        if (!result.Succeeded)
            return Error(result);

        return Ok(new { message = "Роль назначена" });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("add-sales")]
    public async Task<IActionResult> AddSales(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return NotFound(new ApiResponse<string>(HttpStatusCode.NotFound, "Пользователь не найден"));

        await userManager.AddClaimAsync(user, new Claim("Department", "Sales"));
        return Ok(new { message = "Пользователь добавлен в Sales" });
    }

    private IActionResult Error(IdentityResult result)
    {
        var message = string.Join("; ", result.Errors.Select(e => e.Description));
        return BadRequest(new ApiResponse<string>(HttpStatusCode.BadRequest, message));
    }
}
