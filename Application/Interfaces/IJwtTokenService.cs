using Application.DTOs;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    Task<LoginResponse> GenerateToken(string userId);
}