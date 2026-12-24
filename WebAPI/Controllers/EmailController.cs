using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmailController(
    IEmailSender emailSender,
    ILogger<EmailController> logger) : ControllerBase
{
    private IEmailSender _emailSender = emailSender;
    private ILogger<EmailController> _logger = logger;

    [HttpPost("send")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> SendEmail(SendEmailRequest request)
    {
        var failed = new List<string>();

        foreach (var to in request.To)
        {
            try
            {
                await _emailSender.SendEmailAsync(to, request.Subject, request.Body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email was not sent to {to}", to);
                failed.Add($"{to}: {ex.Message}");
            }
        }

        if (failed.Count == 0)
            return new ApiResponse<string>(HttpStatusCode.OK, "Email sent to all!");

        Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        return new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not sent: " + string.Join(" | ", failed));
    }
}