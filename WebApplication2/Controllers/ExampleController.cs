/// <summary>
/// דוגמה לשימוש ב-Middlewares בקונטרולר
/// 
/// כאשר זורקים Exception כלשהו בפונקציה זו,
/// ה-ExceptionHandlingMiddleware יתפוס אותו, יתרגום לסטטוס קוד מתאים ויחזיר JSON
/// </summary>

using Microsoft.AspNetCore.Mvc;
using WebApplication2.BLL;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExampleController : ControllerBase
    {
        private readonly IGiftBLL _giftService;
        private readonly ILogger<ExampleController> _logger;

        public ExampleController(IGiftBLL giftService, ILogger<ExampleController> logger)
        {
            _giftService = giftService;
            _logger = logger;
        }

/// <summary>
/// Example of throwing a BusinessException, resulting in 409 Conflict.
/// </summary>
        [HttpPost("transfer-invalid")]
        /// <summary>
        /// Example of throwing a BusinessException, resulting in 409 Conflict.
        /// </summary>
        /// <param name="giftId">The gift ID (not used in this example).</param>
        /// <response code="409">Conflict due to business logic error.</response>
        public Task<IActionResult> TransferInvalidGift(int giftId)
        {
            _logger.LogInformation("ניסיון להעברת מתנה לא תקינה");
            throw new BusinessException("כמות המתנה חייבת להיות גדולה מ-0");
        }

/// <summary>
        /// Example of throwing a KeyNotFoundException, resulting in 404 Not Found.
        /// </summary>
        [HttpGet("get-nonexistent/{id}")]
        /// <summary>
        /// Example of throwing a KeyNotFoundException, resulting in 404 Not Found.
        /// </summary>
        /// <param name="id">The gift ID that does not exist.</param>
        /// <response code="404">Not found if the gift does not exist.</response>
        public Task<IActionResult> GetNonexistentGift(int id)
        {
            _logger.LogInformation("חיפוש מתנה שאינה קיימת: {GiftId}", id);
            throw new KeyNotFoundException($"המתנה עם ID {id} לא קיימת");
        }

/// <summary>
        /// Example of throwing an ArgumentException, resulting in 400 Bad Request.
        /// </summary>
        [HttpPost("create-invalid")]
        /// <summary>
        /// Example of throwing an ArgumentException, resulting in 400 Bad Request.
        /// </summary>
        /// <param name="name">The gift name, which is invalid if empty.</param>
        /// <returns>A success message if valid.</returns>
        /// <response code="200">Gift created successfully if name is provided.</response>
        /// <response code="400">Bad request if name is empty.</response>
        public Task<IActionResult> CreateInvalidGift(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                _logger.LogWarning("ניסיון ליצור מתנה ללא שם");
                throw new ArgumentException("שם המתנה לא יכול להיות ריק");
            }
            return Task.FromResult<IActionResult>(Ok(new { message = "מתנה נוצרה בהצלחה" }));
        }

/// <summary>
        /// Example of throwing a general Exception, resulting in 500 Internal Server Error.
        /// </summary>
        [HttpGet("trigger-error")]
        /// <summary>
        /// Example of throwing a general Exception, resulting in 500 Internal Server Error.
        /// </summary>
        /// <response code="500">Internal server error.</response>
        public Task<IActionResult> TriggerError()
        {
            _logger.LogError("זריקת שגיאה כללית לבדיקה");
            throw new Exception("שגיאה כללית בשרת");
        }

/// <summary>
        /// Example of a successful request, resulting in 200 OK.
        /// </summary>
        [HttpGet("success/{id}")]
        /// <summary>
        /// Example of a successful request, resulting in 200 OK.
        /// </summary>
        /// <param name="id">The example ID.</param>
        /// <returns>Success data with ID and timestamp.</returns>
        /// <response code="200">Request completed successfully.</response>
        public Task<IActionResult> SuccessExample(int id)
        {
            _logger.LogInformation("הבקשה עברה בהצלחה");
            return Task.FromResult<IActionResult>(Ok(new 
            { 
                id = id, 
                message = "הבקשה בוצעה בהצלחה",
                timestamp = DateTime.UtcNow
            }));
        }
    }
}

/*
דוגמאות של תגובות שתתקבלנה:

1. POST /api/example/transfer-invalid
   Response Status: 409
   Body:
   {
     "statusCode": 409,
     "message": "כמות המתנה חייבת להיות גדולה מ-0",
     "type": "BusinessException"
   }

2. GET /api/example/get-nonexistent/999
   Response Status: 404
   Body:
   {
     "statusCode": 404,
     "message": "המתנה עם ID 999 לא קיימת",
     "type": "KeyNotFoundException"
   }

3. POST /api/example/create-invalid?name=
   Response Status: 400
   Body:
   {
     "statusCode": 400,
     "message": "שם המתנה לא יכול להיות ריק",
     "type": "ArgumentException"
   }

4. GET /api/example/trigger-error
   Response Status: 500
   Body:
   {
     "statusCode": 500,
     "message": "אירעה שגיאה בשרת. אנא נסו שנית מאוחר יותר",
     "type": "InternalServerError"
   }

5. GET /api/example/success/123
   Response Status: 200
   Body:
   {
     "id": 123,
     "message": "הבקשה בוצעה בהצלחה",
     "timestamp": "2026-02-09T10:30:45.123Z"
   }

Logs שיתרשמו:
[Information] בקשה נכנסת - שיטה: GET, נתיב: /api/example/success/123, IP: 127.0.0.1
[Information] הבקשה עברה בהצלחה
[Information] תגובה יוצאת - סטטוס: 200, נתיב: /api/example/success/123, זמן: 45ms
*/
