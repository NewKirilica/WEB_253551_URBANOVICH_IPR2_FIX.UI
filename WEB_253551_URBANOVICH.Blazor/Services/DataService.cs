using System.Net.Http.Json;
using WEB_253551_URBANOVICH.Domain.Entities;
using WEB_253551_URBANOVICH.Domain.Models;

namespace WEB_253551_URBANOVICH.Blazor.Services;

public sealed class DataService : IDataService
{
    private readonly IHttpClientFactory _http;

    private readonly List<Category> _categories = new();
    private readonly List<Dish> _dishes = new();

    public IReadOnlyList<Category> Categories => _categories;
    public IReadOnlyList<Dish> Dishes => _dishes;

    public string? SelectedCategory { get; private set; }
    public int CurrentPage { get; private set; } = 1;
    public int TotalPages { get; private set; } = 1;
    public int PageSize { get; private set; } = 3;

    public DataService(IHttpClientFactory http)
    {
        _http = http;
    }

    public async Task LoadCategoriesAsync(CancellationToken ct = default)
    {
        var client = _http.CreateClient("Api");
        var resp = await client.GetFromJsonAsync<ResponseData<List<Category>>>("api/categories", ct);

        _categories.Clear();
        if (resp?.IsSuccess == true && resp.Data != null)
            _categories.AddRange(resp.Data);
    }

    public async Task LoadDishesAsync(string? categoryNormalizedName, int pageNo, CancellationToken ct = default)
    {
        SelectedCategory = string.IsNullOrWhiteSpace(categoryNormalizedName) ? null : categoryNormalizedName;

        if (pageNo < 1) pageNo = 1;

        var client = _http.CreateClient("Api");
        var url = $"api/dishes?pageNo={pageNo}&pageSize={PageSize}";
        if (!string.IsNullOrWhiteSpace(SelectedCategory))
            url += $"&category={Uri.EscapeDataString(SelectedCategory)}";

        var resp = await client.GetFromJsonAsync<ResponseData<ListModel<Dish>>>(url, ct);

        _dishes.Clear();
        if (resp?.IsSuccess == true && resp.Data != null)
        {
            _dishes.AddRange(resp.Data.Items);
            CurrentPage = resp.Data.CurrentPage;
            TotalPages = resp.Data.TotalPages;
        }
        else
        {
            CurrentPage = 1;
            TotalPages = 1;
        }
    }
}
