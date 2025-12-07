namespace MatchApp.Application.DTOs;

public record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? ProfilePictureUrl,
    string? Bio,
    DateTime? DateOfBirth,
    string? Location,
    DateTime CreatedAt
);

public record CreateUserDto(
    string FirstName,
    string LastName,
    string Email,
    string? ProfilePictureUrl,
    string? Bio,
    DateTime? DateOfBirth,
    string? Location
);

public record UpdateUserDto(
    string? FirstName,
    string? LastName,
    string? ProfilePictureUrl,
    string? Bio,
    DateTime? DateOfBirth,
    string? Location
);
