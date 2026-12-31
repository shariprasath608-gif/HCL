using System.ComponentModel.DataAnnotations;

namespace Day3Api.DTOs;

public record CreateProductDto(
    [Required, StringLength(80)] string Name,
    [Range(typeof(decimal), "0.01", "100000")] decimal Price,
    [Range(0, 100000)] int Stock,
    [Range(1, int.MaxValue)] int CategoryId);

public record UpdateProductDto(
    [Required, StringLength(80)] string Name,
    [Range(typeof(decimal), "0.01", "100000")] decimal Price,
    [Range(0, 100000)] int Stock,
    [Range(1, int.MaxValue)] int CategoryId,
    [Required, MinLength(8), MaxLength(8)] byte[] RowVersion);

public record ProductDto(int Id, string Name, decimal Price, int Stock, int CategoryId, byte[] RowVersion);
public record CategoryDto(int Id, string Name);
