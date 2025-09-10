using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using AgentDemo.Api.Controllers;
using AgentDemo.Api.Data;
using AgentDemo.Api.Models;

namespace AgentDemo.Tests;

public class UserControllerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UserController _controller;
    private readonly ILogger<UserController> _logger;

    public UserControllerTests()
    {
        // Create in-memory database for testing
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        
        // Create logger
        using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<UserController>();
        
        _controller = new UserController(_context, _logger);

        // Seed test data
        SeedTestData();
    }

    private void SeedTestData()
    {
        var testUser = new User
        {
            Id = 1,
            Name = "Existing User",
            Email = "existing@example.com"
        };

        _context.Users.Add(testUser);
        _context.SaveChanges();
    }

    #region Register Tests

    [Fact]
    public async Task Register_WithValidData_CreatesUser()
    {
        // Arrange
        var newUser = new User
        {
            Name = "John Doe",
            Email = "john.doe@example.com"
        };

        // Act
        var result = await _controller.Register(newUser);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdUser = Assert.IsType<User>(createdResult.Value);
        
        Assert.True(createdUser.Id > 0);
        Assert.Equal("John Doe", createdUser.Name);
        Assert.Equal("john.doe@example.com", createdUser.Email);
    }

    [Fact]
    public async Task Register_WithInvalidModelState_ReturnsBadRequest()
    {
        // Arrange
        var invalidUser = new User
        {
            Name = "Test User",
            Email = "invalid-email" // Invalid email format
        };
        
        // Force ModelState to be invalid
        _controller.ModelState.AddModelError("Email", "Invalid email format");

        // Act
        var result = await _controller.Register(invalidUser);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.IsType<SerializableError>(badRequestResult.Value);
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsBadRequest()
    {
        // Arrange
        var duplicateUser = new User
        {
            Name = "Duplicate User",
            Email = "existing@example.com" // Same as seeded data
        };

        // Act
        var result = await _controller.Register(duplicateUser);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("A user with this email address already exists", badRequestResult.Value);
    }

    [Fact]
    public async Task Register_WithDifferentCaseEmail_ReturnsBadRequest()
    {
        // Arrange
        var duplicateUser = new User
        {
            Name = "Duplicate User",
            Email = "EXISTING@EXAMPLE.COM" // Same email, different case
        };

        // Act
        var result = await _controller.Register(duplicateUser);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("A user with this email address already exists", badRequestResult.Value);
    }

    [Fact]
    public async Task Register_NormalizesEmailToLowercase()
    {
        // Arrange
        var newUser = new User
        {
            Name = "Test User",
            Email = "TEST.USER@EXAMPLE.COM"
        };

        // Act
        var result = await _controller.Register(newUser);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdUser = Assert.IsType<User>(createdResult.Value);
        
        Assert.Equal("test.user@example.com", createdUser.Email);
    }

    [Fact]
    public async Task Register_TrimsWhitespace()
    {
        // Arrange
        var newUser = new User
        {
            Name = "  Test User  ",
            Email = "  test@example.com  "
        };

        // Act
        var result = await _controller.Register(newUser);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdUser = Assert.IsType<User>(createdResult.Value);
        
        Assert.Equal("Test User", createdUser.Name);
        Assert.Equal("test@example.com", createdUser.Email);
    }

    [Fact]
    public async Task Register_WithDatabaseException_ReturnsInternalServerError()
    {
        // Arrange
        var validUser = new User
        {
            Name = "Test User",
            Email = "test@example.com"
        };

        // Dispose context to force exception
        _context.Dispose();

        // Act
        var result = await _controller.Register(validUser);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
        Assert.Equal("An error occurred while registering the user", statusResult.Value);
    }

    #endregion

    #region GetUser Tests

    [Fact]
    public async Task GetUser_WithValidId_ReturnsUser()
    {
        // Act
        var result = await _controller.GetUser(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var user = Assert.IsType<User>(okResult.Value);
        Assert.Equal(1, user.Id);
        Assert.Equal("Existing User", user.Name);
        Assert.Equal("existing@example.com", user.Email);
    }

    [Fact]
    public async Task GetUser_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetUser(999);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("User with id 999 not found", notFoundResult.Value);
    }

    [Fact]
    public async Task GetUser_WithDatabaseException_ReturnsInternalServerError()
    {
        // Arrange - Dispose context to force exception
        _context.Dispose();

        // Act
        var result = await _controller.GetUser(1);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
        Assert.Equal("An error occurred while retrieving the user", statusResult.Value);
    }

    #endregion

    public void Dispose()
    {
        _context.Dispose();
    }
}