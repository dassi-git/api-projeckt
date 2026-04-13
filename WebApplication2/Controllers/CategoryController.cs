using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication2.Constants;
using WebApplication2.Models.DTO;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryBLL _categoryBll;
    public CategoryController(ICategoryBLL categoryBll) => _categoryBll = categoryBll;

    [HttpGet] // פתוח לכולם לצפייה
    /// <summary>
    /// Retrieves all categories.
    /// </summary>
    /// <returns>A list of all categories.</returns>
    /// <response code="200">Returns the list of categories.</response>
    public async Task<IActionResult> Get() => Ok(await _categoryBll.GetAllCategories());

    [Authorize(Roles = AppConstants.ManagerRole)] // רק למנהל
    [HttpPost]
    /// <summary>
    /// Adds a new category. Requires manager role.
    /// </summary>
    /// <param name="category">The category data to add.</param>
    /// <returns>A success message.</returns>
    /// <response code="200">Category added successfully.</response>
    /// <response code="401">Unauthorized if not manager.</response>
    /// <response code="400">Bad request if category data is invalid.</response>
    public async Task<IActionResult> Post([FromBody] CategoryDTO category)
    {
        await _categoryBll.AddCategory(category);
        return Ok("Category added successfully");
    }

    [Authorize(Roles = AppConstants.ManagerRole)]
    [HttpPut]
    /// <summary>
    /// Updates an existing category. Requires manager role.
    /// </summary>
    /// <param name="category">The category data to update.</param>
    /// <returns>A success message.</returns>
    /// <response code="200">Category updated successfully.</response>
    /// <response code="401">Unauthorized if not manager.</response>
    /// <response code="400">Bad request if category data is invalid.</response>
    public async Task<IActionResult> Update([FromBody] CategoryDTO category)
    {
        await _categoryBll.UpdateCategory(category);
        return Ok("Category updated successfully");
    }

    [Authorize(Roles = AppConstants.ManagerRole)]
    [HttpDelete("{id}")]
    /// <summary>
    /// Deletes a category by ID. Requires manager role.
    /// </summary>
    /// <param name="id">The ID of the category to delete.</param>
    /// <returns>A success message.</returns>
    /// <response code="200">Category deleted successfully.</response>
    /// <response code="401">Unauthorized if not manager.</response>
    /// <response code="404">Not found if category does not exist.</response>
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryBll.DeleteCategory(id);
        return Ok("Category deleted successfully");
    }
}