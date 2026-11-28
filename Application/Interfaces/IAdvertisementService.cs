using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IAdvertisementService
{
    Task<ApiResponse<bool>> AddAdvertisementAsync(CreateAdvertisementDto dto);
    Task<ApiResponse<bool>> UpdateAdvertisementAsync(UpdateAdvertisementDto dto);
    Task<ApiResponse<bool>> DeleteAdvertisementAsync(int id);
    Task<ApiResponse<GetAdvertisementDto>> GetAdvertisementAsync(int id);
    Task<PagedResponse<List<GetAdvertisementDto>>> GetAdvertisementsAsync(AdvertisementFilter filter);
    Task<ApiResponse<List<GetAdvertisementDto>>> GetLatestAdvertisementsAsync(int top);
    Task<ApiResponse<List<GetAdvertisementDto>>> GetMostFavoritedAdvertisementsAsync(int top);
}