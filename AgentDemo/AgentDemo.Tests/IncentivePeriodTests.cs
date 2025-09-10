using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using AgentDemo.Api.Controllers;
using AgentDemo.Api.Data;
using AgentDemo.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace AgentDemo.Tests;

public class IncentivePeriodControllerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly IncentivePeriodController _controller;
    private readonly ILogger<IncentivePeriodController> _logger;

    public IncentivePeriodControllerTests()
    {
        // Create in-memory database for testing
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        
        // Create logger mock
        using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<IncentivePeriodController>();
        
        _controller = new IncentivePeriodController(_context, _logger);

        // Seed test data
        SeedTestData();
    }

    private void SeedTestData()
    {
        var testPeriods = new List<IncentivePeriod>
        {
            new IncentivePeriod
            {
                Id = 1,
                StartDate = DateTime.Parse("2024-01-01"),
                EndDate = DateTime.Parse("2024-03-31"),
                LastModifiedDate = DateTime.UtcNow,
                LastModifiedBy = 1,
                IsDeleted = false
            },
            new IncentivePeriod
            {
                Id = 2,
                StartDate = DateTime.Parse("2024-04-01"),
                EndDate = DateTime.Parse("2024-06-30"),
                LastModifiedDate = DateTime.UtcNow,
                LastModifiedBy = 1,
                IsDeleted = false
            },
            new IncentivePeriod
            {
                Id = 3,
                StartDate = DateTime.Parse("2024-07-01"),
                EndDate = DateTime.Parse("2024-09-30"),
                LastModifiedDate = DateTime.UtcNow,
                LastModifiedBy = 1,
                IsDeleted = true // Soft deleted
            }
        };

        _context.IncentivePeriods.AddRange(testPeriods);
        _context.SaveChanges();
    }

    #region GetIncentivePeriods Tests

    [Fact]
    public async Task GetIncentivePeriods_ReturnsAllActiveRecords()
    {
        // Act
        var result = await _controller.GetIncentivePeriods();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var periods = Assert.IsAssignableFrom<IEnumerable<IncentivePeriod>>(okResult.Value);
        
        var periodList = periods.ToList();
        Assert.Equal(2, periodList.Count); // Should exclude soft deleted record
        Assert.All(periodList, p => Assert.False(p.IsDeleted));
    }

    [Fact]
    public async Task GetIncentivePeriods_OrdersByStartDateDescending()
    {
        // Act
        var result = await _controller.GetIncentivePeriods();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var periods = Assert.IsAssignableFrom<IEnumerable<IncentivePeriod>>(okResult.Value);
        
        var periodList = periods.ToList();
        Assert.Equal(DateTime.Parse("2024-04-01"), periodList[0].StartDate);
        Assert.Equal(DateTime.Parse("2024-01-01"), periodList[1].StartDate);
    }

    [Fact]
    public async Task GetIncentivePeriods_WithDatabaseException_ReturnsInternalServerError()
    {
        // Arrange - Create a controller with a disposed context to force an exception
        _context.Dispose();
        
        // Act
        var result = await _controller.GetIncentivePeriods();

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
        Assert.Equal("An error occurred while retrieving incentive periods", statusResult.Value);
    }

    #endregion

    #region GetIncentivePeriod Tests

    [Fact]
    public async Task GetIncentivePeriod_WithValidId_ReturnsRecord()
    {
        // Act
        var result = await _controller.GetIncentivePeriod(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var period = Assert.IsType<IncentivePeriod>(okResult.Value);
        Assert.Equal(1, period.Id);
        Assert.Equal(DateTime.Parse("2024-01-01"), period.StartDate);
    }

    [Fact]
    public async Task GetIncentivePeriod_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetIncentivePeriod(999);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("Incentive period with id 999 not found", notFoundResult.Value);
    }

    [Fact]
    public async Task GetIncentivePeriod_WithSoftDeletedId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetIncentivePeriod(3);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("Incentive period with id 3 not found", notFoundResult.Value);
    }

    [Fact]
    public async Task GetIncentivePeriod_WithDatabaseException_ReturnsInternalServerError()
    {
        // Arrange - Create a new controller with disposed context
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        context.Dispose(); // Dispose to force exception
        
        var controller = new IncentivePeriodController(context, _logger);

        // Act
        var result = await controller.GetIncentivePeriod(1);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
        Assert.Equal("An error occurred while retrieving the incentive period", statusResult.Value);
    }

    #endregion

    #region CreateIncentivePeriod Tests

    [Fact]
    public async Task CreateIncentivePeriod_WithValidData_CreatesRecord()
    {
        // Arrange
        var newPeriod = new IncentivePeriod
        {
            StartDate = DateTime.Parse("2025-01-01"),
            EndDate = DateTime.Parse("2025-03-31"),
            LastModifiedBy = 2
        };

        // Act
        var result = await _controller.CreateIncentivePeriod(newPeriod);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdPeriod = Assert.IsType<IncentivePeriod>(createdResult.Value);
        
        Assert.True(createdPeriod.Id > 0);
        Assert.Equal(DateTime.Parse("2025-01-01"), createdPeriod.StartDate);
        Assert.Equal(DateTime.Parse("2025-03-31"), createdPeriod.EndDate);
        Assert.False(createdPeriod.IsDeleted);
        Assert.Equal(2, createdPeriod.LastModifiedBy);
    }

    [Fact]
    public async Task CreateIncentivePeriod_WithInvalidModelState_ReturnsBadRequest()
    {
        // Arrange
        var invalidPeriod = new IncentivePeriod
        {
            StartDate = DateTime.Parse("2025-01-01"),
            EndDate = DateTime.Parse("2025-03-31")
        };
        
        // Force ModelState to be invalid
        _controller.ModelState.AddModelError("TestField", "Test error message");

        // Act
        var result = await _controller.CreateIncentivePeriod(invalidPeriod);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.IsType<SerializableError>(badRequestResult.Value);
    }

    [Fact]
    public async Task CreateIncentivePeriod_WithEndDateBeforeStartDate_ReturnsBadRequest()
    {
        // Arrange
        var invalidPeriod = new IncentivePeriod
        {
            StartDate = DateTime.Parse("2025-03-31"),
            EndDate = DateTime.Parse("2025-01-01"), // End before start
            LastModifiedBy = 2
        };

        // Act
        var result = await _controller.CreateIncentivePeriod(invalidPeriod);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("End date must be after start date", badRequestResult.Value);
    }

    [Fact]
    public async Task CreateIncentivePeriod_WithOverlappingDates_ReturnsBadRequest()
    {
        // Arrange
        var overlappingPeriod = new IncentivePeriod
        {
            StartDate = DateTime.Parse("2024-02-01"), // Overlaps with existing period
            EndDate = DateTime.Parse("2024-04-30"),
            LastModifiedBy = 2
        };

        // Act
        var result = await _controller.CreateIncentivePeriod(overlappingPeriod);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("The specified date range overlaps with an existing incentive period", badRequestResult.Value);
    }

    [Fact]
    public async Task CreateIncentivePeriod_WithDatabaseException_ReturnsInternalServerError()
    {
        // Arrange
        var validPeriod = new IncentivePeriod
        {
            StartDate = DateTime.Parse("2025-10-01"),
            EndDate = DateTime.Parse("2025-12-31"),
            LastModifiedBy = 2
        };

        // Dispose context to force exception
        _context.Dispose();

        // Act
        var result = await _controller.CreateIncentivePeriod(validPeriod);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
        Assert.Equal("An error occurred while creating the incentive period", statusResult.Value);
    }

    #endregion

    #region UpdateIncentivePeriod Tests

    [Fact]
    public async Task UpdateIncentivePeriod_WithValidData_UpdatesRecord()
    {
        // Arrange
        var updatedPeriod = new IncentivePeriod
        {
            Id = 1,
            StartDate = DateTime.Parse("2024-01-15"), // Updated start date
            EndDate = DateTime.Parse("2024-03-15"),   // Updated end date
            LastModifiedBy = 3
        };

        // Act
        var result = await _controller.UpdateIncentivePeriod(1, updatedPeriod);

        // Assert
        Assert.IsType<NoContentResult>(result);

        // Verify the update
        var updatedRecord = await _context.IncentivePeriods.FindAsync(1L);
        Assert.Equal(DateTime.Parse("2024-01-15"), updatedRecord!.StartDate);
        Assert.Equal(DateTime.Parse("2024-03-15"), updatedRecord.EndDate);
        Assert.Equal(3, updatedRecord.LastModifiedBy);
    }

    [Fact]
    public async Task UpdateIncentivePeriod_WithMismatchedId_ReturnsBadRequest()
    {
        // Arrange
        var period = new IncentivePeriod
        {
            Id = 2, // Different from URL parameter
            StartDate = DateTime.Parse("2024-01-01"),
            EndDate = DateTime.Parse("2024-03-31")
        };

        // Act
        var result = await _controller.UpdateIncentivePeriod(1, period);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Id in URL does not match id in request body", badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateIncentivePeriod_WithInvalidModelState_ReturnsBadRequest()
    {
        // Arrange
        var period = new IncentivePeriod
        {
            Id = 1,
            StartDate = DateTime.Parse("2024-01-01"),
            EndDate = DateTime.Parse("2024-03-31")
        };
        
        // Force ModelState to be invalid
        _controller.ModelState.AddModelError("TestField", "Test error message");

        // Act
        var result = await _controller.UpdateIncentivePeriod(1, period);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.IsType<SerializableError>(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateIncentivePeriod_WithEndDateBeforeStartDate_ReturnsBadRequest()
    {
        // Arrange
        var invalidPeriod = new IncentivePeriod
        {
            Id = 1,
            StartDate = DateTime.Parse("2024-03-31"),
            EndDate = DateTime.Parse("2024-01-01"), // End before start
            LastModifiedBy = 3
        };

        // Act
        var result = await _controller.UpdateIncentivePeriod(1, invalidPeriod);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("End date must be after start date", badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateIncentivePeriod_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var period = new IncentivePeriod
        {
            Id = 999,
            StartDate = DateTime.Parse("2024-01-01"),
            EndDate = DateTime.Parse("2024-03-31")
        };

        // Act
        var result = await _controller.UpdateIncentivePeriod(999, period);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Incentive period with id 999 not found", notFoundResult.Value);
    }

    [Fact]
    public async Task UpdateIncentivePeriod_WithOverlappingDates_ReturnsBadRequest()
    {
        // Arrange - Update period 1 to overlap with period 2
        var updatedPeriod = new IncentivePeriod
        {
            Id = 1,
            StartDate = DateTime.Parse("2024-05-01"), // Overlaps with period 2
            EndDate = DateTime.Parse("2024-07-31"),
            LastModifiedBy = 3
        };

        // Act
        var result = await _controller.UpdateIncentivePeriod(1, updatedPeriod);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("The specified date range overlaps with an existing incentive period", badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateIncentivePeriod_WithDatabaseException_ReturnsInternalServerError()
    {
        // Arrange
        var validPeriod = new IncentivePeriod
        {
            Id = 1,
            StartDate = DateTime.Parse("2024-01-01"),
            EndDate = DateTime.Parse("2024-03-31")
        };

        // Dispose context to force exception
        _context.Dispose();

        // Act
        var result = await _controller.UpdateIncentivePeriod(1, validPeriod);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusResult.StatusCode);
        Assert.Equal("An error occurred while updating the incentive period", statusResult.Value);
    }

    #endregion

    #region DeleteIncentivePeriod Tests

    [Fact]
    public async Task DeleteIncentivePeriod_WithValidId_SoftDeletesRecord()
    {
        // Act
        var result = await _controller.DeleteIncentivePeriod(1);

        // Assert
        Assert.IsType<NoContentResult>(result);

        // Verify soft delete
        var deletedRecord = await _context.IncentivePeriods.FindAsync(1L);
        Assert.True(deletedRecord!.IsDeleted);
        Assert.True(deletedRecord.LastModifiedDate > DateTime.UtcNow.AddMinutes(-1));
    }

    [Fact]
    public async Task DeleteIncentivePeriod_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.DeleteIncentivePeriod(999);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Incentive period with id 999 not found", notFoundResult.Value);
    }

    [Fact]
    public async Task DeleteIncentivePeriod_WithAlreadyDeletedId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.DeleteIncentivePeriod(3); // Already soft deleted

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Incentive period with id 3 not found", notFoundResult.Value);
    }

    [Fact]
    public async Task DeleteIncentivePeriod_WithDatabaseException_ReturnsInternalServerError()
    {
        // Arrange - Dispose context to force exception
        _context.Dispose();

        // Act
        var result = await _controller.DeleteIncentivePeriod(1);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusResult.StatusCode);
        Assert.Equal("An error occurred while deleting the incentive period", statusResult.Value);
    }

    #endregion

    #region Edge Cases Tests

    [Fact]
    public async Task CreateIncentivePeriod_WithSameDateRange_IsAllowed()
    {
        // Arrange - Create period with exact same dates as deleted record
        var newPeriod = new IncentivePeriod
        {
            StartDate = DateTime.Parse("2024-07-01"), // Same as deleted record
            EndDate = DateTime.Parse("2024-09-30"),   // Same as deleted record
            LastModifiedBy = 2
        };

        // Act
        var result = await _controller.CreateIncentivePeriod(newPeriod);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdPeriod = Assert.IsType<IncentivePeriod>(createdResult.Value);
        Assert.True(createdPeriod.Id > 0);
    }

    [Fact]
    public async Task UpdateIncentivePeriod_ToSameDates_IsAllowed()
    {
        // Arrange - Update to same dates (should be allowed for same record)
        var updatedPeriod = new IncentivePeriod
        {
            Id = 1,
            StartDate = DateTime.Parse("2024-01-01"), // Same as current
            EndDate = DateTime.Parse("2024-03-31"),   // Same as current
            LastModifiedBy = 3
        };

        // Act
        var result = await _controller.UpdateIncentivePeriod(1, updatedPeriod);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    #endregion

    public void Dispose()
    {
        _context.Dispose();
    }
}
