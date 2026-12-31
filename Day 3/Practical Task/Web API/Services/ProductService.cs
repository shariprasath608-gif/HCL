using Day3Api.Data;
using Day3Api.DTOs;
using Day3Api.Infrastructure;
using Day3Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Day3Api.Services;

public class ProductService(ShopDbContext db)
{
    private static ProductDto ToDto(Product p) => new(p.Id, p.Name, p.Price, p.Stock, p.CategoryId, p.RowVersion);

    public Task<List<ProductDto>> GetAllAsync(CancellationToken ct) =>
        db.Products.AsNoTracking().OrderBy(p => p.Id)
          .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.CategoryId, p.RowVersion)).ToListAsync(ct);

    public async Task<ProductDto> GetAsync(int id, CancellationToken ct) =>
        ToDto(await db.Products.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new ApiException(404, "Product not found."));

    public Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct) =>
        db.Categories.AsNoTracking().OrderBy(c => c.Id).Select(c => new CategoryDto(c.Id, c.Name)).ToListAsync(ct);

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken ct)
    {
        await CheckCategoryAsync(dto.CategoryId, ct);
        CheckName(dto.Name);
        var product = new Product { Name = dto.Name.Trim(), Price = dto.Price, Stock = dto.Stock, CategoryId = dto.CategoryId };
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return ToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, CancellationToken ct)
    {
        await CheckCategoryAsync(dto.CategoryId, ct);
        CheckName(dto.Name);
        var product = await FindAsync(id, ct);
        CheckVersion(product, dto.RowVersion);
        product.Name = dto.Name.Trim();
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.CategoryId = dto.CategoryId;
        await db.SaveChangesAsync(ct);
        return ToDto(product);
    }

    public async Task DeleteAsync(int id, byte[] rowVersion, CancellationToken ct)
    {
        var product = await FindAsync(id, ct);
        CheckVersion(product, rowVersion);
        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
    }

    private async Task<Product> FindAsync(int id, CancellationToken ct) =>
        await db.Products.FindAsync(new object[] { id }, ct) ?? throw new ApiException(404, "Product not found.");
    private async Task CheckCategoryAsync(int id, CancellationToken ct)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == id, ct))
            throw new ApiException(400, "Category does not exist.");
    }
    private static void CheckName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ApiException(400, "Product name is required.");
    }
    private void CheckVersion(Product product, byte[] version)
    {
        if (!product.RowVersion.SequenceEqual(version))
            throw new ApiException(409, "The product changed. Reload it and try again.");
        db.Entry(product).Property(p => p.RowVersion).OriginalValue = version;
    }
}
