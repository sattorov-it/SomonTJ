using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Mappers;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class SearchService(ISearchRepository searchRepository, ICurrentUserService currentUserService) : ISearchService
{
    private ISearchRepository repository = searchRepository;
    private ICurrentUserService currentUser = currentUserService;

    public async Task<ApiResponse<bool>> AddSearchAsync(CreateSearchDto dto)
    {
        var myId = await currentUser.GetUserIdAsync();
        if (!currentUser.IsStaff || dto.UserId == 0)
        {
            if (myId == null)
                return new ApiResponse<bool>(HttpStatusCode.Forbidden, "Сначала заполните профиль.", false);
            dto.UserId = myId.Value;
        }

        var search = new Search()
        {
            Query = dto.Query,
            UserId = dto.UserId
        };
        var res = await repository.AddSearchAsync(search);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeleteSearchAsync(int id)
    {
        if (!currentUser.IsStaff)
        {
            var search = await repository.GetSearchAsync(id);
            if (search != null && search.UserId != await currentUser.GetUserIdAsync())
                return new ApiResponse<bool>(HttpStatusCode.Forbidden, "Это не ваша запись.", false);
        }

        var res = await repository.DeleteSearchAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Search with id {id} not found.", res);
    }

    public async Task<PagedResponse<List<GetSearchDto>>> GetSearchesAsync(SearchFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        if (!currentUser.IsStaff)
        {
            // обычный пользователь видит только свои записи
            filter.UserId = await currentUser.GetUserIdAsync() ?? 0;
        }

        var (searches, totalRecords) = await repository.GetSearchesAsync(filter);
        var res = searches.Select(v => v.ToDto()).ToList();
        return new PagedResponse<List<GetSearchDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }
    public async Task<ApiResponse<bool>> DeleteSearchesByUserAsync(int userId)
    {
        if (!currentUser.IsStaff && userId != await currentUser.GetUserIdAsync())
            return new ApiResponse<bool>(HttpStatusCode.Forbidden, "Можно удалить только свою историю.", false);

        var res = await repository.DeleteSearchesByUserAsync(userId);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Searches of user with id {userId} not found.", res);
    }
}