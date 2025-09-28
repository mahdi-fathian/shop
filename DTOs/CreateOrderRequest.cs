using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MyApp.Api.DTOs;

public class CreateOrderRequest
{
    [Required]
    public int UserId { get; set; }
    [Required]
    [MinLength(1)]
    public List<CreateOrderItemRequest> OrderItems { get; set; } = new();
}

public class CreateOrderItemRequest
{
    [Required]
    public int ProductId { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}