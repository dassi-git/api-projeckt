using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication2.BLL;
using WebApplication2.Models.DTO;
using WebApplication2.Constants;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorController : ControllerBase
    {
        private readonly IDonorBLL _donorBll;

        public DonorController(IDonorBLL donorBll) => _donorBll = donorBll;

        [HttpGet]
        /// <summary>
        /// Retrieves all donors.
        /// </summary>
        /// <returns>A list of all donors.</returns>
        /// <response code="200">Returns the list of donors.</response>
        public async Task<IActionResult> GetAll() => Ok(await _donorBll.GetAllDonorsAsync());

        [HttpGet("search")]
        /// <summary>
        /// Searches for donors based on optional filters.
        /// </summary>
        /// <param name="name">Optional name filter.</param>
        /// <param name="email">Optional email filter.</param>
        /// <param name="giftName">Optional gift name filter.</param>
        /// <returns>A list of matching donors.</returns>
        /// <response code="200">Returns the filtered list of donors.</response>
        public async Task<IActionResult> Search([FromQuery] string? name, [FromQuery] string? email, [FromQuery] string? giftName)
        {
            var results = await _donorBll.GetDonorsByFilterAsync(name, email, giftName);
            return Ok(results);
        }

        [Authorize(Roles = AppConstants.ManagerRole)]
        [HttpPost]
        /// <summary>
        /// Adds a new donor. Requires manager role.
        /// </summary>
        /// <param name="createDonor">The donor data to add.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Donor added successfully.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="400">Bad request if donor data is invalid.</response>
        public async Task<IActionResult> Add([FromBody] CreateDonorDTO createDonor)
        {
            var donor = new DonorDTO
            {
                Name = createDonor.Name,
                Email = createDonor.Email,
                Address = createDonor.Address
            };
            await _donorBll.AddDonorAsync(donor);
            return Ok(new { message = "התורם נוסף בהצלחה!" });
        }

        [HttpPut("{id}")]
        /// <summary>
        /// Updates an existing donor.
        /// </summary>
        /// <param name="id">The ID of the donor to update.</param>
        /// <param name="donor">The updated donor data.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Donor updated successfully.</response>
        /// <response code="400">Bad request if data is invalid.</response>
        /// <response code="404">Not found if donor does not exist.</response>
        public async Task<IActionResult> Update(int id, [FromBody] DonorDTO donor)
        {
            donor.Id = id;
            await _donorBll.UpdateDonorAsync(donor);
            return Ok(new { message = "התורם עודכן בהצלחה!" });
        }

        [Authorize(Roles = AppConstants.ManagerRole)]
        [HttpDelete("{id}")]
        /// <summary>
        /// Deletes a donor by ID. Requires manager role.
        /// </summary>
        /// <param name="id">The ID of the donor to delete.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Donor deleted successfully.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="404">Not found if donor does not exist.</response>
        public async Task<IActionResult> Delete(int id)
        {
            await _donorBll.DeleteDonorAsync(id);
            return Ok(new { message = "התורם נמחק בהצלחה!" });
        }
    }
}