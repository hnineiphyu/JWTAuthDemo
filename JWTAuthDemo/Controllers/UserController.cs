using JWTAuthDemo.Data;
using JWTAuthDemo.Models;
using JWTAuthDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace JWTAuthDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class USerController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDBContext _context;
        private readonly TokenService _tokenService;

        public USerController(ApplicationDBContext context, IConfiguration configuration, TokenService tokenService)
        { 
            _context= context;
            _configuration= configuration;
            _tokenService = tokenService;
        }
        // get all user controller
        [Authorize]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Role
                })
                .ToListAsync();

            return Ok(users);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(User User)
        {   
            _context.Users.Add(User);
            await _context.SaveChangesAsync();
            return Ok(User);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest user)
        {
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == user.Username && u.Password == user.Password);
            if (dbUser == null)
            {
                return Unauthorized("Invalid username or password");
            }
            var accessToken = _tokenService.GenerateAccessToken(dbUser);
            var refreshToken = _tokenService.GenerateRefreshToken();
            return Ok(new { Token = accessToken, RefreshToken = refreshToken });
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] TokenModel model)
        {
            var refreshtoken = _tokenService.GetRefreshToken(model.RefreshToken);
            if (refreshtoken == null)
            {
                return Unauthorized("Invalid refresh token");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == refreshtoken.UserId);
            if (user == null)
            {
                return Unauthorized("User not found");
            } 

            var newAccessToken = _tokenService.GenerateAccessToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id);
            //revoke old refresh token 
            _tokenService.RevokeRefreshToken(refreshtoken.RefreshUserToken);

            return Ok(new { accessToken= newAccessToken, refreshtoken= newRefreshToken });
        }
    }
}
