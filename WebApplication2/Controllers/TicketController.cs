using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WebApplication2.BLL;
using WebApplication2.Models.DTO;
using WebApplication2.Constants;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderBLL _orderBll;

        public OrderController(IOrderBLL orderBll)

        {
            _orderBll = orderBll;
        }

        [HttpPost("checkout")]
        [Authorize]
        /// <summary>
        /// Processes a checkout for the user's order.
        /// </summary>
        /// <param name="orderDto">The order data including items.</param>
        /// <returns>A success message with order ID.</returns>
        /// <response code="200">Order placed successfully.</response>
        /// <response code="400">Bad request if cart is empty or business logic error.</response>
        /// <response code="401">Unauthorized if user not identified.</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> Checkout([FromBody] OrderDTO orderDto)
        {
            if (orderDto == null || orderDto.OrderItems == null || orderDto.OrderItems.Count == 0)
            {
                return BadRequest("סל הקניות ריק");
            }

            try
            {
                // קבלת ה-userId מהטוקן
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized("משתמש לא מזוהה");
                }

                orderDto.UserId = userId; // שימוש ב-userId מהטוקן
                int orderId = await _orderBll.PlaceOrderAsync(orderDto);
                return Ok(new { Message = "ההזמנה בוצעה בהצלחה!", OrderId = orderId });
            }
            catch (BusinessException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Checkout: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, $"אירעה שגיאה בעיבוד ההזמנה: {ex.Message}");
            }
        }

        [HttpGet("purchasers/{giftId}")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Retrieves purchasers for a specific gift. Requires manager role.
        /// </summary>
        /// <param name="giftId">The ID of the gift.</param>
        /// <returns>A list of purchasers.</returns>
        /// <response code="200">Returns the list of purchasers.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="404">Not found if no purchasers.</response>
        public async Task<IActionResult> GetPurchasers(int giftId)
        {
            var purchasers = await _orderBll.GetPurchasersForGiftAsync(giftId);
            if (purchasers == null || purchasers.Count == 0)
            {
                return NotFound("לא נמצאו רוכשים למתנה זו");
            }
            return Ok(purchasers);
        }

        [HttpGet("all")]
        [Authorize(Roles = AppConstants.ManagerRole)]
        /// <summary>
        /// Retrieves all orders. Requires manager role.
        /// </summary>
        /// <returns>A list of all orders.</returns>
        /// <response code="200">Returns the list of orders.</response>
        /// <response code="401">Unauthorized if not manager.</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderBll.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch (Exception)
            {
                return StatusCode(500, "אירעה שגיאה בטעינת ההזמנות");
            }
        }

        [HttpGet("user/history/{userId}")]
        /// <summary>
        /// Retrieves order history for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>The user's order history.</returns>
        /// <response code="200">Returns the order history.</response>
        /// <response code="404">Not found if no orders for the user.</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> GetUserOrderHistory(int userId)
        {
            try
            {
                var orders = await _orderBll.GetUserHistoryAsync(userId);
                if (orders == null || orders.Count == 0)
                {
                    return NotFound("לא נמצאו הזמנות עבור משתמש זה");
                }
                return Ok(orders);
            }
            catch (Exception)
            {
                return StatusCode(500, "אירעה שגיאה בעת fetch היסטוריית ההזמנה");
            }
        }

        [HttpPost("confirm/{orderId}")]
        /// <summary>
        /// Confirms an order.
        /// </summary>
        /// <param name="orderId">The ID of the order to confirm.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Order confirmed successfully.</response>
        /// <response code="404">Not found if order does not exist.</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> ConfirmOrder(int orderId)
        {
            try
            {
                await _orderBll.ConfirmOrderAsync(orderId);
                return Ok("ההזמנה אושרה בהצלחה");
            }
            catch (BusinessException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "אירעה שגיאה באישור ההזמנה");
            }
        }

        [HttpPost("{orderId}/add-item")]
        [AllowAnonymous]
        /// <summary>
        /// Adds an item to an existing order. No authorization required.
        /// </summary>
        /// <param name="orderId">The ID of the order.</param>
        /// <param name="request">The item details to add.</param>
        /// <returns>A success message.</returns>
        /// <response code="200">Item added successfully.</response>
        /// <response code="400">Bad request if business logic error.</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> AddItemToOrder(int orderId, [FromBody] AddItemRequest request)
        {
            try
            {
                await _orderBll.AddItemToOrderAsync(orderId, request.GiftId, request.Quantity);
                return Ok("הפריט נוסף להזמנה");
            }
            catch (BusinessException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "אירעה שגיאה");
            }
        }
    }

    public class AddItemRequest
    {
        public int GiftId { get; set; }
        public int Quantity { get; set; }
    }
}