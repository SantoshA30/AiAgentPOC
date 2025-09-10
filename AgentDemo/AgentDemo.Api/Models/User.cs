using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Swashbuckle.AspNetCore.Annotations;

namespace AgentDemo.Api.Models;

/// <summary>
/// Represents a user in the system
/// </summary>
[SwaggerSchema(Description = "A user account with basic information")]
public class User
{
    /// <summary>
    /// Unique identifier for the user
    /// </summary>
    [SwaggerSchema(Description = "The unique identifier for the user", ReadOnly = true)]
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Full name of the user
    /// </summary>
    [SwaggerSchema(Description = "The full name of the user")]
    [Required]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the user (must be unique)
    /// </summary>
    [SwaggerSchema(Description = "The email address of the user (must be unique)")]
    [Required]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
}