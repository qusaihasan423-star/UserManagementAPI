using UserManagementAPI.Models;
using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IUserStore, UserStore>();

var app = builder.Build();

// Pipeline order: Error handling -> Authentication -> Logging
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/users", (int? page, int? pageSize, IUserStore store) =>
{
    var requestedPage = page ?? 1;
    var requestedPageSize = pageSize ?? 10;

    if (requestedPage < 1)
    {
        return Results.BadRequest(new { error = "page must be greater than or equal to 1." });
    }

    if (requestedPageSize < 1 || requestedPageSize > 100)
    {
        return Results.BadRequest(new { error = "pageSize must be between 1 and 100." });
    }

    return Results.Ok(store.GetPage(requestedPage, requestedPageSize));
})
    .WithName("GetUsers")
    .WithSummary("Get a paginated list of users")
    .Produces<UsersPageResponse>()
    .Produces(StatusCodes.Status400BadRequest);

app.MapGet("/users/{id}", IResult (string id, IUserStore store) =>
{
    if (!int.TryParse(id, out var userId) || userId < 1)
    {
        return Results.BadRequest(new { error = "ID must be a positive integer." });
    }

    var user = store.GetById(userId);
    return user is null
        ? Results.NotFound(new { error = $"User with ID {userId} was not found." })
        : Results.Ok(user);
})
    .WithName("GetUserById")
    .WithSummary("Get a user by ID")
    .Produces<UserResponse>()
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status404NotFound);

app.MapPost("/users", IResult (CreateUserRequest? request, IUserStore store) =>
{
    if (request is null)
    {
        return Results.BadRequest(new { errors = new { request = new[] { "Request body is required." } } });
    }

    var errors = UserRequestValidator.Validate(request);
    if (errors.Count > 0)
    {
        return Results.BadRequest(new { errors });
    }

    var result = store.Create(request);
    if (result.Conflict)
    {
        return Results.Conflict(new { error = "A user with this email already exists." });
    }

    return Results.Created($"/users/{result.User!.Id}", result.User);
})
    .WithName("CreateUser")
    .WithSummary("Create a user")
    .Produces<UserResponse>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status409Conflict);

app.MapPut("/users/{id}", IResult (string id, UpdateUserRequest? request, IUserStore store) =>
{
    if (!int.TryParse(id, out var userId) || userId < 1)
    {
        return Results.BadRequest(new { error = "ID must be a positive integer." });
    }

    if (request is null)
    {
        return Results.BadRequest(new { errors = new { request = new[] { "Request body is required." } } });
    }

    var errors = UserRequestValidator.Validate(request);
    if (errors.Count > 0)
    {
        return Results.BadRequest(new { errors });
    }

    var result = store.Update(userId, request);
    if (result.User is null && !result.Conflict)
    {
        return Results.NotFound(new { error = $"User with ID {userId} was not found." });
    }

    if (result.Conflict)
    {
        return Results.Conflict(new { error = "A user with this email already exists." });
    }

    return Results.Ok(result.User);
})
    .WithName("UpdateUser")
    .WithSummary("Update a user")
    .Produces<UserResponse>()
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status409Conflict);

app.MapDelete("/users/{id}", IResult (string id, IUserStore store) =>
{
    if (!int.TryParse(id, out var userId) || userId < 1)
    {
        return Results.BadRequest(new { error = "ID must be a positive integer." });
    }

    return store.Delete(userId)
        ? Results.NoContent()
        : Results.NotFound(new { error = $"User with ID {userId} was not found." });
})
    .WithName("DeleteUser")
    .WithSummary("Delete a user")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status404NotFound);



app.Run();