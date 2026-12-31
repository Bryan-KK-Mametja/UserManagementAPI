using Microsoft.AspNetCore.Http.HttpResults;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var users = app.MapGroup("/api/users").WithTags("Users");

        users.MapGet("/", (IUserService service, CancellationToken cancellationToken) =>
                TypedResults.Ok(service.GetAll(cancellationToken)))
            .WithName("GetUsers")
            .WithSummary("List users")
            .WithDescription("Returns all users in the in-memory store.")
            .Produces<IReadOnlyList<UserResponse>>(StatusCodes.Status200OK);

        users.MapGet("/{id:guid}", Results<Ok<UserResponse>, ProblemHttpResult> (
                Guid id, IUserService service, CancellationToken cancellationToken) =>
            {
                var user = service.GetById(id, cancellationToken);
                return user is null
                    ? TypedResults.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "User not found",
                        detail: "No user exists with the specified ID.")
                    : TypedResults.Ok(user);
            })
            .WithName("GetUserById")
            .WithSummary("Get a user")
            .WithDescription("Returns a user by ID.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        users.MapPost("/", Results<Created<UserResponse>, ProblemHttpResult> (
                CreateUserRequest? request, IUserService service, CancellationToken cancellationToken) =>
            {
                if (request is null)
                {
                    return TypedResults.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid request",
                        detail: "A user request body is required.");
                }

                var user = service.Create(request, cancellationToken);
                return TypedResults.Created($"/api/users/{user.Id}", user);
            })
            .WithName("CreateUser")
            .WithSummary("Create a user")
            .WithDescription("Creates a user and returns its resource location.")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        users.MapPut("/{id:guid}", Results<Ok<UserResponse>, ProblemHttpResult> (
                Guid id, UpdateUserRequest? request, IUserService service, CancellationToken cancellationToken) =>
            {
                if (request is null)
                {
                    return TypedResults.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid request",
                        detail: "A user request body is required.");
                }

                var user = service.Update(id, request, cancellationToken);
                return user is null
                    ? TypedResults.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "User not found",
                        detail: "No user exists with the specified ID.")
                    : TypedResults.Ok(user);
            })
            .WithName("UpdateUser")
            .WithSummary("Replace a user's details")
            .WithDescription("Replaces the editable details of an existing user.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();

        users.MapDelete("/{id:guid}", Results<NoContent, ProblemHttpResult> (
                Guid id, IUserService service, CancellationToken cancellationToken) =>
                service.Delete(id, cancellationToken)
                    ? TypedResults.NoContent()
                    : TypedResults.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "User not found",
                        detail: "No user exists with the specified ID."))
            .WithName("DeleteUser")
            .WithSummary("Delete a user")
            .WithDescription("Deletes a user by ID.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
