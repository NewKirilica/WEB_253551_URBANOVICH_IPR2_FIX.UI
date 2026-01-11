using WEB_253551_URBANOVICH.Domain.Entities;

namespace WEB_253551_URBANOVICH.Blazor.Services;

public interface IDataService
{
    IReadOnlyList<Category> Categories { get; }
    IReadOnlyList<Dish> Dishes { get; }

    string? SelectedCategory { get; }
    int CurrentPage { get; }
    int TotalPages { get; }
    int PageSize { get; }

    Task LoadCategoriesAsync(CancellationToken ct = default);
    Task LoadDishesAsync(string? categoryNormalizedName, int pageNo, CancellationToken ct = default);
}
