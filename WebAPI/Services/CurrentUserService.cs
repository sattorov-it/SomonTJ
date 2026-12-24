using System.Security.Claims;
using Application.Interfaces;
using Domain.Interfaces;

namespace WebAPI.Services;

public class CurrentUserService(IHttpContextAccessor accessor, IUserRepository userRepository) : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor = accessor;
    private readonly IUserRepository _userRepository = userRepository;

    public bool IsStaff
    {
        get
        {
            var user = _accessor.HttpContext?.User;
            return user != null && (user.IsInRole("Admin") || user.IsInRole("Manager"));
        }
    }

    public async Task<int?> GetUserIdAsync()
    {
        var email = _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email);
        if (email == null)
            return null;

        var user = await _userRepository.GetUserByEmailAsync(email);
        return user?.Id;
    }
}
