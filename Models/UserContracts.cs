using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>Fields required to create a user.</summary>
public sealed record CreateUserRequest
{
    [Required]
    public string? Name { get; init; }

    [Required, EmailAddress]
    public string? Email { get; init; }

    [Range(0, 150)]
    public int Age { get; init; }
}

/// <summary>Fields used to replace a user's editable details.</summary>
public sealed record UpdateUserRequest
{
    [Required]
    public string? Name { get; init; }

    [Required, EmailAddress]
    public string? Email { get; init; }

    [Range(0, 150)]
    public int Age { get; init; }
}

/// <summary>A user returned by the API.</summary>
public sealed record UserResponse(int Id, string Name, string Email, int Age);

/// <summary>A page of users and its pagination metadata.</summary>
public sealed record UsersPageResponse(int Page, int PageSize, int Total, IReadOnlyList<UserResponse> Data);

public static class UserRequestValidator
{
    public static Dictionary<string, string[]> Validate<TRequest>(TRequest request)
    {
        var validationResults = new List<ValidationResult>();
        Validator.TryValidateObject(
            request!,
            new ValidationContext(request!),
            validationResults,
            validateAllProperties: true);

        return validationResults
            .SelectMany(result => result.MemberNames.DefaultIfEmpty("request"), (result, member) => new
            {
                Member = member,
                Message = result.ErrorMessage ?? "The value is invalid."
            })
            .GroupBy(error => error.Member)
            .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray());
    }
}
