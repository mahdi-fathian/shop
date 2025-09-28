using System.ComponentModel.DataAnnotations;

namespace MyApp.Api.DTOs;

public class CreateProductRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "";
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
    [Required]
    public int CategoryId { get; set; }
}

public class UpdateProductRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "";
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
    [Required]
    public int CategoryId { get; set; }
}