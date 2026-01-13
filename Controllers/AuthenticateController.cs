using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MINI64_BACKEND.models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TVCARE_BACKEND.DTOs;
using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthenticateController(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userExists = await _userManager.FindByNameAsync(model.Username);
            if (userExists != null)
                return StatusCode(StatusCodes.Status400BadRequest, new { Status = false, Message = "User already exists" });

            var user = new User
            {
                UserName = model.Username,
                Email = model.Email,
                Initials = model.Initials
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return StatusCode(StatusCodes.Status500InternalServerError, new { Status = false, Message = "User creation failed" });
            await _userManager.AddToRoleAsync(user, "Customer");
            

            return Ok(new { Status = true, Message = "User created successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByNameAsync(model.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var token = GenerateToken(claims);

            return Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.UserName,
                    roles
                }
            });
        }


        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest model)
        {
            // 1. Kiểm tra xem user này đã có trong Database chưa (tìm theo Email)
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                // 2. Nếu CHƯA CÓ: Tạo tài khoản mới
                user = new User
                {
                    UserName = model.Email, // Lấy tên Email làm Username như bạn muốn
                    Email = model.Email,
                    FullName = model.DisplayName, // Lấy tên từ Google
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded) return BadRequest("Không thể tạo tài khoản Google.");

                // 3. Gán Role mặc định là "User"
                await _userManager.AddToRoleAsync(user, "User");
            }

            // 4. Tạo và trả về JWT Token (dùng lại hàm tạo Token có sẵn của bạn)
            var token = await GenerateToken(user);

            return Ok(new { token = token });
        }
        private async Task<string> GenerateToken(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.Email ?? ""),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            return GenerateToken(claims);
        }

        // Class nhận dữ liệu từ Flutter
        public class GoogleLoginRequest
        {
            public string Email { get; set; }
            public string DisplayName { get; set; }
            public string IdToken { get; set; }
        }

        private string GenerateToken(IEnumerable<Claim> claims)
        {
            var jwtSettings = _configuration.GetSection("JWTKey");
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(jwtSettings["TokenExpiryTimeInHour"])),
                Issuer = jwtSettings["ValidIssuer"],
                Audience = jwtSettings["ValidAudience"],
                SigningCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        [Authorize]
        [HttpPost("verify-phone")]
        public async Task<IActionResult> VerifyPhone(
    [FromBody] VerifyPhoneDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            user.FirebaseUid = dto.FirebaseUid;
            user.PhoneNumberConfirmed = true;
            user.IsGuest = false;

            await _userManager.UpdateAsync(user);

            return Ok(new { message = "Phone verified successfully" });
        }
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            return Ok(new
            {
                user.FullName,
                user.PhoneNumber,
                isPhoneVerified = user.PhoneNumberConfirmed,
                user.AvatarUrl,
                user.Address,
                user.Email 
            });
        }


    }
}
