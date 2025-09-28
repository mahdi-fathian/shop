using System.ComponentModel.DataAnnotations;

namespace MyApp.Api.DTOs;

public class CreateCategoryRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "";
    [StringLength(500)]
    public string Description { get; set; } = "";
}

public class UpdateCategoryRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "";
    [StringLength(500)]
    public string Description { get; set; } = "";
}