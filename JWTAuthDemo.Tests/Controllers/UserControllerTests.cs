using JWTAuthDemo.Controllers;
using JWTAuthDemo.Data;
using JWTAuthDemo.Models;
using JWTAuthDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace JWTAuthDemo.Tests.Controllers
{
    public class UserControllerTests
    {
        private readonly ApplicationDBContext _context;
        private readonly USerController _controller;

        public UserControllerTests()
        {
            // Load configuration from existing appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false)
                .Build();

            // Connect to existing SQL Server database
            var options =
                new DbContextOptionsBuilder<ApplicationDBContext>()
                    .UseSqlServer(
                        configuration.GetConnectionString(
                            "DefaultConnection"))
                    .Options;

            _context = new ApplicationDBContext(options);

            var tokenService = new TokenService(
                configuration,
                _context);

            _controller = new USerController(
                _context,
                configuration,
                tokenService);
        }

        [Fact]
        public async Task Register_WithValidUser_ReturnsOkResultWithUser()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser_" + Guid.NewGuid().ToString("N")[..8],
                Password = "password123",
                Role = "User"
            };

            // Act
            var result = await _controller.Register(user);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            // Verify user exists in SQL Server
            var savedUser = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Username == user.Username);

            Assert.NotNull(savedUser);
            Assert.Equal(user.Username, savedUser.Username);
        }
    }
}