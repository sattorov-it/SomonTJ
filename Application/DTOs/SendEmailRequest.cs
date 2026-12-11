using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class SendEmailRequest
{
    [Required, MinLength(1)]
    public List<string> To { get; set; } = new();

    [Required, StringLength(200, MinimumLength = 1)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;
}