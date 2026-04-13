using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.BLL;
using WebApplication2.DAL;
using WebApplication2.Models;
using WebApplication2.Models.DTO;
using WebApplication2.Constants;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RaffleController : ControllerBase
    {
        private readonly RaffleSarviceBLL _raffleSarviceBLL;
        
        public RaffleController(RaffleSarviceBLL raffleSarviceBLL)
        {
            _raffleSarviceBLL = raffleSarviceBLL;
        }
        
        [HttpPost("run/{giftId}")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Runs a raffle for a specific gift. Requires manager role.
        /// </summary>
        /// <param name="giftId">The ID of the gift to raffle.</param>
        /// <returns>The winner information.</returns>
        /// <response code="200">Raffle completed successfully, returns winner data.</response>
        /// <response code="400">Bad request if no tickets for the gift or other errors.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        public async Task<IActionResult> RunRaffle(int giftId)
        {
            try
            {
                var winner = await _raffleSarviceBLL.RunRaffle(giftId);
                if (winner == null)
                {
                    return BadRequest(new { message = "אין כרטיסים למתנה זו" });
                }
                return Ok(new { 
                    message = "הגרלה בוצעה בהצלחה", 
                    winner = new {
                        giftId = winner.GiftId,
                        userId = winner.UserId,
                        giftName = winner.Gift?.Name,
                        winnerName = winner.User?.Name,
                        winnerEmail = winner.User?.Email
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
