using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyApp.Api.DTOs;
using MyApp.Api.Repositories;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepo;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductRepository productRepo, ILogger<ProductsController> logger)
    {
        _productRepo = productRepo;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
    {
        _logger.LogInformation("Getting products page {page}, size {pageSize}", page, pageSize);
        var result = await _productRepo.GetPagedAsync(page, pageSize);
        var dtos = result.Items.Select(p => new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price, CategoryId = p.CategoryId, CategoryName = p.Category?.Name ?? "" });
        return Ok(new PagedResult<ProductDto> { Items = dtos, TotalCount = result.TotalCount, Page = result.Page, PageSize = result.PageSize });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        _logger.LogInformation("Getting product {id}", id);
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null)
        {
            _logger.LogWarning("Product {id} not found", id);
            return NotFound();
        }
        return Ok(new ProductDto { Id = product.Id, Name = product.Name, Price = product.Price, CategoryId = product.CategoryId, CategoryName = product.Category?.Name ?? "" });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Post(CreateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Creating product {name}", request.Name);
        var product = new MyApp.Api.Entities.Product { Name = request.Name, Price = request.Price, CategoryId = request.CategoryId };
        await _productRepo.AddAsync(product);
        _logger.LogInformation("Product {id} created", product.Id);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, new ProductDto { Id = product.Id, Name = product.Name, Price = product.Price, CategoryId = product.CategoryId, CategoryName = product.Category?.Name ?? "" });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Put(int id, UpdateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Updating product {id}", id);
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null)
        {
            _logger.LogWarning("Product {id} not found for update", id);
            return NotFound();
        }

        product.Name = request.Name;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;
        await _productRepo.UpdateAsync(product);
        _logger.LogInformation("Product {id} updated", id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting product {id}", id);
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null)
        {
            _logger.LogWarning("Product {id} not found for delete", id);
            return NotFound();
        }

        await _productRepo.DeleteAsync(id);
        _logger.LogInformation("Product {id} deleted", id);
        return NoContent();
    }
}