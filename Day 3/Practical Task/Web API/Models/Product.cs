using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Day3Api.Models;

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Precision(18, 2)] public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = [];
}
