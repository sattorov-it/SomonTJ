using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IAdvertisementRepository
{
    Task<bool> AddAdvertisementAsync(Advertisements advertisement);
    Task<bool> UpdateAdvertisementAsync(Advertisements advertisement);
    Task<bool> DeleteAdvertisementAsync(int id);
    Task<Advertisements?> GetAdvertisementAsync(int id);
    Task<(List<Advertisements> Items, int TotalRecords)> GetAdvertisementsAsync(AdvertisementFilter filter);
    Task<List<Advertisements>> GetLatestAdvertisementsAsync(int top);
    Task<List<Advertisements>> GetMostFavoritedAdvertisementsAsync(int top);
}