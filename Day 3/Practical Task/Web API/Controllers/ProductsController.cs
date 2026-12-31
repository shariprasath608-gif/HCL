using Day3Api.DTOs;
using Day3Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Day3Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Roles = "Admin,User")]
public class ProductsController(ProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(CancellationToken ct)
        => Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> Get(int id, CancellationToken ct)
        => Ok(await service.GetAsync(id, ct));

    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryDto>>> Categories(CancellationToken ct)
        => Ok(await service.GetCategoriesAsync(ct));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto, CancellationToken ct)
    {
        var product = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductDto dto, CancellationToken ct)
        => Ok(await service.UpdateAsync(id, dto, ct));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id,
        [FromQuery, Required, MinLength(8), MaxLength(8)] byte[] rowVersion, CancellationToken ct)
    {
        await service.DeleteAsync(id, rowVersion, ct);
        return NoContent();
    }
}
