using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentDemo.Api.Data;
using AgentDemo.Api.Models;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace AgentDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[SwaggerTag("User Management")]
public class UserController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserController> _logger;

    public UserController(ApplicationDbContext context, ILogger<UserController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    /// <param name="user">The user registration data</param>
    /// <returns>The created user</returns>
    /// <response code="201">Returns the newly registered user</response>
    /// <response code="400">If the user data is invalid or email already exists</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpPost("register")]
    [SwaggerOperation(
        Summary = "Register a new user",
        Description = "Registers a new user with email uniqueness validation and data normalization"
    )]
    [ProducesResponseType(typeof(User), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<User>> Register([FromBody] User user)
    {
        try
        {
            // Validate the model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if email already exists
            var existingUser = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == user.Email.ToLower());

            if (existingUser)
            {
                return BadRequest("A user with this email address already exists");
            }

            // Normalize email to lowercase for consistency
            user.Email = user.Email.ToLower().Trim();
            user.Name = user.Name.Trim();

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User registered successfully with ID {UserId} and email {Email}",
                user.Id, user.Email);

            return CreatedAtAction(
                nameof(GetUser),
                new { id = user.Id },
                user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user with email {Email}", user?.Email);
            return StatusCode(500, "An error occurred while registering the user");
        }
    }

    /// <summary>
    /// Get user by id
    /// </summary>
    /// <param name="id">The user id</param>
    /// <returns>The user if found</returns>
    /// <response code="200">Returns the user</response>
    /// <response code="404">If the user is not found</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get user by ID", Description = "Retrieves a specific user by their unique identifier")]
    [ProducesResponseType(typeof(User), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<User>> GetUser(long id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound($"User with id {id} not found");
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with id {UserId}", id);
            return StatusCode(500, "An error occurred while retrieving the user");
        }
    }
}