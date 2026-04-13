using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication2.Models.DTO;
using WebApplication2.BLL;
using WebApplication2.Constants;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IUserBll _userBll;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IUserBll userBll, IConfiguration configuration, ILogger<AccountController> logger)
        {
            _userBll = userBll;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("login")]
        /// <summary>
        /// Authenticates a user and returns a JWT token if successful.
        /// </summary>
        /// <param name="login">The login credentials containing email and password.</param>
        /// <returns>An IActionResult containing the JWT token and user info on success, or error messages.</returns>
        /// <response code="200">Login successful, returns token and user data.</response>
        /// <response code="401">Invalid credentials.</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            _logger.LogInformation("Login attempt for email: {Email}", login.Email);

            try
            {
                var user = await _userBll.ValidateUser(login.Email, login.Password);

                if (user != null)
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jwtSecretKey = _configuration[AppConstants.JwtSecretKey] ?? throw new InvalidOperationException("JWT secret key is not configured.");
                    var key = Encoding.ASCII.GetBytes(jwtSecretKey);
                    var expirationHours = _configuration.GetValue<int?>(AppConstants.JwtExpirationHours) ?? 2;

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new[] {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, user.Name),
                            new Claim(ClaimTypes.Email, user.Email),
                            new Claim(ClaimTypes.Role, user.Role)
                        }),
                        Expires = DateTime.UtcNow.AddHours(expirationHours),
                        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    };

                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    _logger.LogInformation("Login successful for email: {Email}", login.Email);

                    return Ok(new
                    {
                        token = tokenHandler.WriteToken(token),
                        user = new
                        {
                            id = user.Id,
                            name = user.Name,
                            email = user.Email,
                            role = user.Role
                        }
                    });
                }

                _logger.LogWarning("Invalid login attempt for email: {Email}", login.Email);
                return Unauthorized("Invalid username or password");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", login.Email);
                return StatusCode(500, new { error = "An error occurred while processing your request." });
            }
        }

        [HttpPost("register")]
        /// <summary>
        /// Registers a new user and automatically logs them in.
        /// </summary>
        /// <param name="userDto">The user registration data.</param>
        /// <returns>An IActionResult with token and user data on success, or error messages.</returns>
        /// <response code="200">Registration successful, returns token and user data.</response>
        /// <response code="400">Invalid input data or registration failed.</response>
        /// <response code="500">Internal server error.</response>
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
        {
            _logger.LogInformation("Registration attempt for email: {Email}", userDto.Email);

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for registration");
                    return BadRequest(ModelState);
                }

                // אם המייל הוא של מנהל, תן לו תפקיד מנהל
                var adminEmail = _configuration["Admin:DefaultManagerEmail"] ?? AppConstants.AdminUserEmail;
                if (string.Equals(userDto.Email, adminEmail, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(userDto.Role, AppConstants.ManagerRole, StringComparison.OrdinalIgnoreCase))
                {
                    userDto.Role = AppConstants.ManagerRole;
                    _logger.LogInformation("Role set to Manager for email: {Email}", userDto.Email);
                }

                await _userBll.AddUser(userDto);
                _logger.LogInformation("User registered successfully: {Email}", userDto.Email);

                // התחבר אוטומטית אחרי הרשמה
                var user = await _userBll.ValidateUser(userDto.Email, userDto.Password ?? string.Empty);
                if (user != null)
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jwtSecretKey = _configuration[AppConstants.JwtSecretKey] ?? throw new InvalidOperationException("JWT secret key is not configured.");
                    var key = Encoding.ASCII.GetBytes(jwtSecretKey);
                    var expirationHours = _configuration.GetValue<int?>(AppConstants.JwtExpirationHours) ?? 2;

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new[] {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, user.Name),
                            new Claim(ClaimTypes.Email, user.Email),
                            new Claim(ClaimTypes.Role, user.Role)
                        }),
                        Expires = DateTime.UtcNow.AddHours(expirationHours),
                        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    };

                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    _logger.LogInformation("User {Email} logged in automatically after registration", user.Email);

                    return Ok(new
                    {
                        token = tokenHandler.WriteToken(token),
                        user = new
                        {
                            id = user.Id,
                            name = user.Name,
                            email = user.Email,
                            role = user.Role
                        },
                        message = "User registered successfully"
                    });
                }


                return Ok(new { message = "User registered successfully. You can now log in." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration error for email: {Email}", userDto?.Email);
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
