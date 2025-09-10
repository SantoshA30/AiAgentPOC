using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Swashbuckle.AspNetCore.Annotations;

namespace AgentDemo.Api.Models;

/// <summary>
/// Represents an incentive period with start and end dates
/// </summary>
[SwaggerSchema(Description = "An incentive period defining a time range for incentive calculations")]
public class IncentivePeriod
{
    /// <summary>
    /// Unique identifier for the incentive period
    /// </summary>
    [SwaggerSchema(Description = "The unique identifier for the incentive period", ReadOnly = true)]
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Start date of the incentive period
    /// </summary>
    [SwaggerSchema(Description = "The start date of the incentive period", Format = "date-time")]
    [Required]
    public DateTime StartDate { get; set; }

    /// <summary>
    /// End date of the incentive period
    /// </summary>
    [SwaggerSchema(Description = "The end date of the incentive period", Format = "date-time")]
    [Required]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Timestamp when the record was last modified
    /// </summary>
    [SwaggerSchema(Description = "Timestamp when the record was last modified", ReadOnly = true)]
    [Column(TypeName = "timestamptz")]
    public DateTime LastModifiedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// ID of the user who last modified the record
    /// </summary>
    [SwaggerSchema(Description = "ID of the user who last modified the record")]
    public int? LastModifiedBy { get; set; }

    /// <summary>
    /// Soft delete flag
    /// </summary>
    [SwaggerSchema(Description = "Indicates if the record is soft deleted", ReadOnly = true)]
    public bool IsDeleted { get; set; } = false;
}