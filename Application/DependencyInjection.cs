using Application.Interfaces;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMemoryCache();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAdvertisementService, AdvertisementService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<ISearchService, SearchService>();

        return services;
    }
}
