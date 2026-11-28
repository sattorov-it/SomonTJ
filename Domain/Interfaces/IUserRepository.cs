using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<bool> AddUserAsync(Users user);
    Task<bool> UpdateUserAsync(Users user);
    Task<bool> DeleteUserAsync(int id);
    Task<Users?> GetUserAsync(int id);
    Task<(List<Users> Items, int TotalRecords)> GetUsersAsync(UserFilter filter);
}