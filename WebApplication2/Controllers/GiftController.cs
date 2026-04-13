using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WebApplication2.Models.DTO;
using WebApplication2.BLL;
using WebApplication2.Constants;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GiftController : ControllerBase
    {
        private readonly IGiftBLL _giftBll;

        public GiftController(IGiftBLL giftBll)
        {
            _giftBll = giftBll;
        }

        [HttpGet]
        /// <summary>
        /// Retrieves gifts, either all or filtered by parameters.
        /// </summary>
        /// <param name="name">Optional gift name filter.</param>
        /// <param name="donorName">Optional donor name filter.</param>
        /// <param name="minPurchasers">Optional minimum purchasers filter.</param>
        /// <returns>A list of gifts.</returns>
        /// <response code="200">Returns the list of gifts.</response>
        public async Task<ActionResult> Get([FromQuery] string? name, [FromQuery] string? donorName, [FromQuery] int? minPurchasers)
        {
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(donorName) && !minPurchasers.HasValue)
            {
                var allGifts = await _giftBll.GetAllGiftsAsync();
                return Ok(allGifts);
            }
            
            var gifts = await _giftBll.GetGiftsByFilterAsync(name, donorName, minPurchasers);
            return Ok(gifts);
        }

        [Authorize(Roles = AppConstants.ManagerRole)]
        [HttpPost]
        /// <summary>
        /// Adds a new gift. Requires manager role.
        /// </summary>
        /// <param name="createGift">The gift data to add.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Gift added successfully.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="400">Bad request if gift data is invalid.</response>
        public async Task<IActionResult> Add([FromBody] CreateGiftDTO createGift)
        {
            var gift = new GiftDTO
            {
                Name = createGift.Name,
                Description = createGift.Description,
                TicketPrice = createGift.TicketPrice,
                Category = createGift.Category ?? string.Empty,
                DonorName = createGift.DonorName ?? string.Empty
            };
            await _giftBll.AddGiftAsync(gift);
            return Ok("המתנה נוספה בהצלחה");
        }

        [Authorize(Roles = AppConstants.ManagerRole)]
        [HttpPut]
        /// <summary>
        /// Updates an existing gift. Requires manager role.
        /// </summary>
        /// <param name="gift">The updated gift data.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Gift updated successfully.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="400">Bad request if data is invalid.</response>
        public async Task<IActionResult> Update([FromBody] GiftDTO gift)
        {
            await _giftBll.UpdateGiftAsync(gift);
            return Ok("המתנה עודכנה בהצלחה");
        }

        [Authorize(Roles = AppConstants.ManagerRole)]
        [HttpDelete("{id}")]
        /// <summary>
        /// Deletes a gift by ID. Requires manager role.
        /// </summary>
        /// <param name="id">The ID of the gift to delete.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Gift deleted successfully.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="409">Conflict if gift cannot be deleted (e.g., has purchasers).</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _giftBll.DeleteGiftAsync(id);
                return Ok("המתנה נמחקה מהמערכת");
            }
            catch (BusinessException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpGet("sorted-by-price")]
        /// <summary>
        /// Retrieves gifts sorted by price.
        /// </summary>
        /// <returns>A list of gifts sorted by price.</returns>
        /// <response code="200">Returns the sorted list of gifts.</response>
        public async Task<IActionResult> GetGiftsByPrice()
        {
            var gifts = await _giftBll.GetGiftsSortedByPriceAsync();
            return Ok(gifts);
        }

        [HttpGet("most-purchased")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Retrieves the most purchased gifts. Requires manager role.
        /// </summary>
        /// <returns>A list of most purchased gifts.</returns>
        /// <response code="200">Returns the list of most purchased gifts.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        public async Task<IActionResult> GetMostPurchased()
        {
            var gifts = await _giftBll.GetMostPurchasedGiftsAsync();
            return Ok(gifts);
        }

        [HttpGet("sales-summary")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Retrieves sales summary. Requires manager role.
        /// </summary>
        /// <returns>The sales summary data.</returns>
        /// <response code="200">Returns the sales summary.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        public async Task<IActionResult> GetSalesSummary()
        {
            var summary = await _giftBll.GetSalesSummaryAsync();
            return Ok(summary);
        }

        [HttpGet("gifts-with-winners")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Retrieves gifts that have winners. Requires manager role.
        /// </summary>
        /// <returns>A list of gifts with winners.</returns>
        /// <response code="200">Returns the list of gifts with winners.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        public async Task<IActionResult> GetGiftsWithWinners()
        {
            var giftsWithWinners = await _giftBll.GetGiftsWithWinnersAsync();
            return Ok(giftsWithWinners);
        }
    }
}