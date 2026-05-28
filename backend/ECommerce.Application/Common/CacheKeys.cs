namespace ECommerce.Application.Common;

public static class CacheKeys
{
    public const string CatalogVersion = "catalog:version";

    public static string Products(
        int version,
        int page,
        int pageSize,
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortBy,
        string? sortOrder)
        => $"products:v{version}:{page}:{pageSize}:{search}:{categoryId}:{minPrice}:{maxPrice}:{sortBy}:{sortOrder}";

    public static string Categories(int version)
        => $"categories:v{version}";
}