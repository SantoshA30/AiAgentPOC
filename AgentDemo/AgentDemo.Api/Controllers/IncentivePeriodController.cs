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
[SwaggerTag("Incentive Period Management")]
public class IncentivePeriodController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<IncentivePeriodController> _logger;

    public IncentivePeriodController(ApplicationDbContext context, ILogger<IncentivePeriodController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all incentive periods (excluding soft deleted)
    /// </summary>
    /// <returns>List of all active incentive periods</returns>
    /// <response code="200">Returns the list of active incentive periods</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet]
    [SwaggerOperation(Summary = "Get all incentive periods", Description = "Retrieves all active incentive periods ordered by start date")]
    [ProducesResponseType(typeof(IEnumerable<IncentivePeriod>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<IncentivePeriod>>> GetIncentivePeriods()
    {
        try
        {
            var incentivePeriods = await _context.IncentivePeriods
                .Where(ip => !ip.IsDeleted)
                .OrderByDescending(ip => ip.StartDate)
                .ToListAsync();

            return Ok(incentivePeriods);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving incentive periods");
            return StatusCode(500, "An error occurred while retrieving incentive periods");
        }
    }

    /// <summary>
    /// Get incentive period by id
    /// </summary>
    /// <param name="id">The id of the incentive period</param>
    /// <returns>The incentive period if found</returns>
    /// <response code="200">Returns the incentive period</response>
    /// <response code="404">If the incentive period is not found</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get incentive period by ID", Description = "Retrieves a specific incentive period by its unique identifier")]
    [ProducesResponseType(typeof(IncentivePeriod), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IncentivePeriod>> GetIncentivePeriod(long id)
    {
        try
        {
            var incentivePeriod = await _context.IncentivePeriods
                .Where(ip => ip.Id == id && !ip.IsDeleted)
                .FirstOrDefaultAsync();

            if (incentivePeriod == null)
            {
                return NotFound($"Incentive period with id {id} not found");
            }

            return Ok(incentivePeriod);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving incentive period with id {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the incentive period");
        }
    }

    /// <summary>
    /// Create a new incentive period
    /// </summary>
    /// <param name="incentivePeriod">The incentive period to create</param>
    /// <returns>The created incentive period</returns>
    /// <response code="201">Returns the newly created incentive period</response>
    /// <response code="400">If the incentive period data is invalid</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpPost]
    [SwaggerOperation(Summary = "Create a new incentive period", Description = "Creates a new incentive period with validation for date ranges and overlaps")]
    [ProducesResponseType(typeof(IncentivePeriod), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IncentivePeriod>> CreateIncentivePeriod(IncentivePeriod incentivePeriod)
    {
        try
        {
            // Validate the model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate date range
            if (incentivePeriod.EndDate <= incentivePeriod.StartDate)
            {
                return BadRequest("End date must be after start date");
            }

            // Check for overlapping periods
            var hasOverlap = await _context.IncentivePeriods
                .Where(ip => !ip.IsDeleted)
                .AnyAsync(ip => 
                    (incentivePeriod.StartDate >= ip.StartDate && incentivePeriod.StartDate < ip.EndDate) ||
                    (incentivePeriod.EndDate > ip.StartDate && incentivePeriod.EndDate <= ip.EndDate) ||
                    (incentivePeriod.StartDate <= ip.StartDate && incentivePeriod.EndDate >= ip.EndDate));

            if (hasOverlap)
            {
                return BadRequest("The specified date range overlaps with an existing incentive period");
            }

            // Set audit fields
            incentivePeriod.LastModifiedDate = DateTime.UtcNow;
            incentivePeriod.IsDeleted = false;

            _context.IncentivePeriods.Add(incentivePeriod);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetIncentivePeriod),
                new { id = incentivePeriod.Id },
                incentivePeriod);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating incentive period");
            return StatusCode(500, "An error occurred while creating the incentive period");
        }
    }

    /// <summary>
    /// Update an existing incentive period
    /// </summary>
    /// <param name="id">The id of the incentive period to update</param>
    /// <param name="incentivePeriod">The updated incentive period data</param>
    /// <returns>No content if successful</returns>
    /// <response code="204">If the incentive period was updated successfully</response>
    /// <response code="400">If the incentive period data is invalid</response>
    /// <response code="404">If the incentive period is not found</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Update an existing incentive period", Description = "Updates an existing incentive period with validation for date ranges and overlaps")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> UpdateIncentivePeriod(long id, IncentivePeriod incentivePeriod)
    {
        try
        {
            if (id != incentivePeriod.Id)
            {
                return BadRequest("Id in URL does not match id in request body");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate date range
            if (incentivePeriod.EndDate <= incentivePeriod.StartDate)
            {
                return BadRequest("End date must be after start date");
            }

            var existingPeriod = await _context.IncentivePeriods
                .Where(ip => ip.Id == id && !ip.IsDeleted)
                .FirstOrDefaultAsync();

            if (existingPeriod == null)
            {
                return NotFound($"Incentive period with id {id} not found");
            }

            // Check for overlapping periods (excluding the current one)
            var hasOverlap = await _context.IncentivePeriods
                .Where(ip => !ip.IsDeleted && ip.Id != id)
                .AnyAsync(ip => 
                    (incentivePeriod.StartDate >= ip.StartDate && incentivePeriod.StartDate < ip.EndDate) ||
                    (incentivePeriod.EndDate > ip.StartDate && incentivePeriod.EndDate <= ip.EndDate) ||
                    (incentivePeriod.StartDate <= ip.StartDate && incentivePeriod.EndDate >= ip.EndDate));

            if (hasOverlap)
            {
                return BadRequest("The specified date range overlaps with an existing incentive period");
            }

            // Update fields
            existingPeriod.StartDate = incentivePeriod.StartDate;
            existingPeriod.EndDate = incentivePeriod.EndDate;
            existingPeriod.LastModifiedDate = DateTime.UtcNow;
            existingPeriod.LastModifiedBy = incentivePeriod.LastModifiedBy;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating incentive period with id {Id}", id);
            return StatusCode(500, "An error occurred while updating the incentive period");
        }
    }

    /// <summary>
    /// Soft delete an incentive period
    /// </summary>
    /// <param name="id">The id of the incentive period to delete</param>
    /// <returns>No content if successful</returns>
    /// <response code="204">If the incentive period was deleted successfully</response>
    /// <response code="404">If the incentive period is not found</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Delete an incentive period", Description = "Soft deletes an incentive period by marking it as deleted")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> DeleteIncentivePeriod(long id)
    {
        try
        {
            var incentivePeriod = await _context.IncentivePeriods
                .Where(ip => ip.Id == id && !ip.IsDeleted)
                .FirstOrDefaultAsync();

            if (incentivePeriod == null)
            {
                return NotFound($"Incentive period with id {id} not found");
            }

            // Soft delete
            incentivePeriod.IsDeleted = true;
            incentivePeriod.LastModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting incentive period with id {Id}", id);
            return StatusCode(500, "An error occurred while deleting the incentive period");
        }
    }
}