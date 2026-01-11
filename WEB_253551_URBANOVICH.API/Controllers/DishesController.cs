using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_253551_URBANOVICH.API.Services;
using WEB_253551_URBANOVICH.Domain.Entities;
using WEB_253551_URBANOVICH.Domain.Models;

namespace WEB_253551_URBANOVICH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DishesController : ControllerBase
{
    private readonly IProductService _service;

    public DishesController(IProductService service) => _service = service;

    // READ: доступно всем (для каталога)
    [HttpGet]
    [AllowAnonymous]
    public async Task<ResponseData<ListModel<Dish>>> GetList(
        [FromQuery] string? category,
        [FromQuery] int pageNo = 1,
        [FromQuery] int pageSize = 3)
        => await _service.GetProductListAsync(category, pageNo, pageSize);

    // READ: доступно всем
    [HttpGet("byid/{id:int}")]
    [AllowAnonymous]
    public async Task<ResponseData<Dish>> GetById(int id)
        => await _service.GetProductByIdAsync(id);

    // WRITE: только admin
    [HttpPost]
    [Authorize(Policy = "admin")]
    public async Task<ResponseData<Dish>> Create([FromBody] Dish dish)
        => await _service.CreateProductAsync(dish);

    // WRITE: только admin
    [HttpPut("{id:int}")]
    [Authorize(Policy = "admin")]
    public async Task<ResponseData<Dish>> Update(int id, [FromBody] Dish dish)
        => await _service.UpdateProductAsync(id, dish);

    // WRITE: только admin
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "admin")]
    public async Task<ResponseData<bool>> Delete(int id)
        => await _service.DeleteProductAsync(id);
}
