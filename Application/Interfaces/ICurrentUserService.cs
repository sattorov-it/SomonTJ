namespace Application.Interfaces;

public interface ICurrentUserService
{
    // Admin или Manager
    bool IsStaff { get; }

    // Id профиля в таблице Users, null если профиль не заполнен
    Task<int?> GetUserIdAsync();
}
