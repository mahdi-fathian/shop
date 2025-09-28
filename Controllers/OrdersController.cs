using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyApp.Api.DTOs;
using MyApp.Api.Entities;
using MyApp.Api.Repositories;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderRepository orderRepo, IProductRepository productRepo, ILogger<OrdersController> logger)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
    {
        _logger.LogInformation("Getting orders page {page}, size {pageSize}", page, pageSize);
        var result = await _orderRepo.GetPagedAsync(page, pageSize);
        var dtos = result.Items.Select(o => new OrderDto
        {
            Id = o.Id,
            UserId = o.UserId,
            Username = o.User?.Username ?? "",
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            OrderItems = o.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? "",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        });
        return Ok(new PagedResult<OrderDto> { Items = dtos, TotalCount = result.TotalCount, Page = result.Page, PageSize = result.PageSize });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        _logger.LogInformation("Getting order {id}", id);
        var order = await _orderRepo.GetByIdAsync(id);
        if (order == null)
        {
            _logger.LogWarning("Order {id} not found", id);
            return NotFound();
        }
        var dto = new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            Username = order.User?.Username ?? "",
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderItems = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? "",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };
        return Ok(dto);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        _logger.LogInformation("Getting orders for user {userId}", userId);
        var orders = await _orderRepo.GetByUserIdAsync(userId);
        var dtos = orders.Select(o => new OrderDto
        {
            Id = o.Id,
            UserId = o.UserId,
            Username = o.User?.Username ?? "",
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            OrderItems = o.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? "",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        });
        return Ok(dtos);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Creating order for user {userId}", request.UserId);

        // Calculate total and create order items
        decimal total = 0;
        var orderItems = new List<OrderItem>();
        foreach (var item in request.OrderItems)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId);
            if (product == null)
            {
                _logger.LogWarning("Product {productId} not found", item.ProductId);
                return BadRequest($"Product {item.ProductId} not found");
            }
            var orderItem = new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            };
            orderItems.Add(orderItem);
            total += product.Price * item.Quantity;
        }

        var order = new Order
        {
            UserId = request.UserId,
            TotalAmount = total,
            OrderItems = orderItems
        };

        await _orderRepo.AddAsync(order);
        _logger.LogInformation("Order {id} created", order.Id);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order.Id);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting order {id}", id);
        var order = await _orderRepo.GetByIdAsync(id);
        if (order == null)
        {
            _logger.LogWarning("Order {id} not found for delete", id);
            return NotFound();
        }

        await _orderRepo.DeleteAsync(id);
        _logger.LogInformation("Order {id} deleted", id);
        return NoContent();
    }
}