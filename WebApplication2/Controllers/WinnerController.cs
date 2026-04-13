using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.DAL;
using WebApplication2.Models;
using WebApplication2.BLL;
using WebApplication2.Constants;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
// controller for all the crud actions on winner
namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WinnerController : ControllerBase
    {
        private readonly WinnerDal _winnerDal;
        private readonly IEmailService _emailService;
        
        public WinnerController(WinnerDal winnerDal, IEmailService emailService) {
            _winnerDal = winnerDal;
            _emailService = emailService;
        }
        // GET: api/winner
        [HttpGet]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Retrieves all winners. Requires manager role.
        /// </summary>
        /// <returns>A list of all winners.</returns>
        /// <response code="200">Returns the list of winners.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        public async Task<ActionResult<List<WinnerModel>>> Get()
        {
            var winners = await _winnerDal.GetAllWinners();
            return Ok(winners);
        }

        // GET api/winner/5
        [HttpGet("{id}")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Retrieves a winner by ID. Requires manager role.
        /// </summary>
        /// <param name="id">The ID of the winner.</param>
        /// <returns>The winner data.</returns>
        /// <response code="200">Returns the winner.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="404">Not found if winner does not exist.</response>
        public async Task<WinnerModel?> Get(int id)
        {
            return await _winnerDal.WinnerBYId(id);
        }

        // POST api/winner
        [HttpPost]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Adds a new winner and sends notification email. Requires manager role.
        /// </summary>
        /// <param name="winnerModel">The winner data to add.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Winner added and email sent successfully.</response>
        /// <response code="400">Bad request if data invalid or error occurred.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        public async Task<IActionResult> Post([FromBody] WinnerModel winnerModel)
        {
            try
            {
                await _winnerDal.AddWinner(winnerModel);
                
                // שליחת מייל אוטומטית לזוכה
                var winner = await _winnerDal.WinnerBYId(winnerModel.Id);
                if (winner != null)
                {
                    await _emailService.SendWinnerNotificationAsync(
                        winner.User?.Email ?? string.Empty,
                        winner.User?.Name ?? string.Empty,
                        winner.Gift?.Name ?? string.Empty
                    );
                }
                
                return Ok("זוכה נוסף בהצלחה ומייל נשלח");
            }
            catch (BusinessException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"שגיאה: {ex.Message}");
            }
        }
  

        // PUT api/<ValuesController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        // POST api/winner/send-email/{winnerId}
        [HttpPost("send-email/{winnerId}")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Sends a winner notification email. Requires manager role.
        /// </summary>
        /// <param name="winnerId">The ID of the winner.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Email sent successfully.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="404">Not found if winner does not exist.</response>
        /// <response code="400">Bad request if email sending failed.</response>
        public async Task<IActionResult> SendWinnerEmail(int winnerId)
        {
            try
            {
                var winner = await _winnerDal.WinnerBYId(winnerId);
                if (winner == null)
                {
                    return NotFound("זוכה לא נמצא");
                }

                await _emailService.SendWinnerNotificationAsync(
                    winner.User?.Email ?? string.Empty, 
                    winner.User?.Name ?? string.Empty, 
                    winner.Gift?.Name ?? string.Empty
                );

                return Ok("מייל נשלח בהצלחה");
            }
            catch (Exception ex)
            {
                return BadRequest($"שגיאה בשליחת מייל: {ex.Message}");
            }
        }

        // DELETE api/winner/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Deletes a winner by ID. Requires manager role.
        /// </summary>
        /// <param name="id">The ID of the winner to delete.</param>
        /// <response code="200">Winner deleted successfully.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="404">Not found if winner does not exist.</response>
        public async Task Delete(int id)
        {
            await _winnerDal.DeleteWinner(id);
            
        }
    }
}
