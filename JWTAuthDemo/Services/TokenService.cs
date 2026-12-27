using JWTAuthDemo.Data;
using JWTAuthDemo.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace JWTAuthDemo.Services
{
    public class TokenService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDBContext _context;
        public TokenService(IConfiguration configuration, ApplicationDBContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        public string GenerateToken(string username, string role)
        {
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:securitykey"] ?? string.Empty);
            var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddMinutes(15),
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
        public string GenerateAccessToken(User user) //generateaccess token with user 
        {
            var claims = new[]
         {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role)
         };

            var securityKey = _configuration["JwtSettings:securitykey"];
            if (string.IsNullOrEmpty(securityKey))
            {
                throw new InvalidOperationException("JWT security key is not configured.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiryMinutesString = _configuration["JwtSettings:AccessTokenExpiryMinutes"];
            if (string.IsNullOrEmpty(expiryMinutesString) || !double.TryParse(expiryMinutesString, out var expiryMinutes))
            {
                throw new InvalidOperationException("JWT access token expiry minutes is not configured or invalid.");
            }

            var expires = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //generateRefreshtoken with userid 
        public string GenerateRefreshToken(int userId)
        {
            var refreshToken = new RefreshToken
            {
                UserId = userId,
                TokenId = Guid.NewGuid().ToString(),
                RefreshUserToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)),
                ExpiryDate = DateTime.UtcNow.AddDays(7) // Set the expiry date for the refresh token
            };
            _context.RefreshTokens.Add(refreshToken);
            _context.SaveChanges();
            return refreshToken.RefreshUserToken;
        }

        // refresh token 
        public RefreshToken? GetRefreshToken(string refreshToken)
        {
            return _context.RefreshTokens.FirstOrDefault(rt => rt.RefreshUserToken == refreshToken);
        }
        public void RevokeRefreshToken(string refreshToken)
        {
            var token = _context.RefreshTokens.FirstOrDefault(rt => rt.RefreshUserToken == refreshToken);
            if (token != null)
            {
                _context.RefreshTokens.Remove(token);
                _context.SaveChanges();
            }
        }
    }
}
