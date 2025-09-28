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
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepo;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(ICategoryRepository categoryRepo, ILogger<CategoriesController> logger)
    {
        _categoryRepo = categoryRepo;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
    {
        _logger.LogInformation("Getting categories page {page}, size {pageSize}", page, pageSize);
        var result = await _categoryRepo.GetPagedAsync(page, pageSize);
        var dtos = result.Items.Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description });
        return Ok(new PagedResult<CategoryDto> { Items = dtos, TotalCount = result.TotalCount, Page = result.Page, PageSize = result.PageSize });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        _logger.LogInformation("Getting category {id}", id);
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null)
        {
            _logger.LogWarning("Category {id} not found", id);
            return NotFound();
        }
        return Ok(new CategoryDto { Id = category.Id, Name = category.Name, Description = category.Description });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Post(CreateCategoryRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Creating category {name}", request.Name);
        var category = new MyApp.Api.Entities.Category { Name = request.Name, Description = request.Description };
        await _categoryRepo.AddAsync(category);
        _logger.LogInformation("Category {id} created", category.Id);
        return CreatedAtAction(nameof(Get), new { id = category.Id }, new CategoryDto { Id = category.Id, Name = category.Name, Description = category.Description });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Put(int id, UpdateCategoryRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Updating category {id}", id);
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null)
        {
            _logger.LogWarning("Category {id} not found for update", id);
            return NotFound();
        }

        category.Name = request.Name;
        category.Description = request.Description;
        await _categoryRepo.UpdateAsync(category);
        _logger.LogInformation("Category {id} updated", id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting category {id}", id);
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null)
        {
            _logger.LogWarning("Category {id} not found for delete", id);
            return NotFound();
        }

        await _categoryRepo.DeleteAsync(id);
        _logger.LogInformation("Category {id} deleted", id);
        return NoContent();
    }
}