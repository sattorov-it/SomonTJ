using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(ApplicationDbContext appDbContext) : IUserRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddUserAsync(Users user)
    {
        _context.Users.Add(user);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateUserAsync(Users user)
    {
        var u = await _context.Users.FirstOrDefaultAsync(x => x.Id == user.Id);
        if (u == null)
        {
            return false;
        }

        u.FullName = user.FullName;
        u.Email = user.Email;
        u.Phone = user.Phone;
        u.CityId = user.CityId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user != null)
        {
            _context.Users.Remove(user);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Users?> GetUserAsync(int id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Users?> GetUserByEmailAsync(string email)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());
    }

    public async Task<(List<Users> Items, int TotalRecords)> GetUsersAsync(UserFilter filter)
    {
        var users = _context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            users = users.Where(x => EF.Functions.ILike(x.FullName, SqlLike.Contains(filter.FullName)));
        }

        if (filter.CityId.HasValue)
        {
            users = users.Where(x => x.CityId == filter.CityId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            users = users.Where(x => EF.Functions.ILike(x.Email, SqlLike.Contains(filter.Email)));
        }

        var totalRecords = await users.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Users>(), totalRecords);
        }

        var items = await users
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalRecords);
    }
}