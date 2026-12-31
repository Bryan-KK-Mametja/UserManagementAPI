using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>Payload for creating a user.</summary>
public sealed record CreateUserRequest
{
    /// <summary>The user's first name.</summary>
    [Required, MaxLength(100)]
    public required string FirstName { get; init; }

    /// <summary>The user's last name.</summary>
    [Required, MaxLength(100)]
    public required string LastName { get; init; }

    /// <summary>The user's email address.</summary>
    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }

    /// <summary>The user's department.</summary>
    [MaxLength(100)]
    public string? Department { get; init; }
}

/// <summary>Payload for replacing a user's editable details.</summary>
public sealed record UpdateUserRequest
{
    /// <summary>The user's first name.</summary>
    [Required, MaxLength(100)]
    public required string FirstName { get; init; }

    /// <summary>The user's last name.</summary>
    [Required, MaxLength(100)]
    public required string LastName { get; init; }

    /// <summary>The user's email address.</summary>
    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }

    /// <summary>The user's department.</summary>
    [MaxLength(100)]
    public string? Department { get; init; }
}

/// <summary>A user returned by the API.</summary>
public sealed record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? Department,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
