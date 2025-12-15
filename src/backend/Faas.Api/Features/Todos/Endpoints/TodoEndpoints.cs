using Faas.Api.Common.Errors;
using Faas.Api.Features.Todos.Contracts;
using Faas.Api.Features.Todos.Domain;
using Faas.Api.Features.Todos.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace Faas.Api.Features.Todos.Endpoints;

/// <summary>
/// Endpoint definitions for todo resources.
/// </summary>
public static class TodoEndpoints
{
    public static void MapCreateTodo(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/todos", async (
            [FromBody] CreateTodoRequest request,
            [FromServices] ITodoStore store,
            ILogger<Todo> logger,
            CancellationToken ct) =>
        {
            logger.LogInformation("Creating todo with title: {Title}", request.Title);

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.Problem(
                    ProblemDetailsExtensions.ValidationError(
                        "Validation failed",
                        new Dictionary<string, string[]>
                        {
                            ["title"] = ["Title is required"]
                        }));
            }

            var todo = Todo.Create(request.Title, request.Description);
            await store.CreateAsync(todo, ct);

            logger.LogInformation("Created todo {TodoId}", todo.Id);

            var response = MapToResponse(todo);
            return Results.Created($"/api/todos/{todo.Id}", response);
        })
        .WithName("CreateTodo")
        .WithTags("Todos")
        .Produces<TodoResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    public static void MapGetTodo(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/todos/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ITodoStore store,
            CancellationToken ct) =>
        {
            var todo = await store.GetByIdAsync(id, ct);

            if (todo is null)
            {
                return Results.Problem(
                    ProblemDetailsExtensions.NotFound("Todo", id.ToString()));
            }

            return Results.Ok(MapToResponse(todo));
        })
        .WithName("GetTodo")
        .WithTags("Todos")
        .Produces<TodoResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }

    public static void MapListTodos(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/todos", async (
            [FromServices] ITodoStore store,
            CancellationToken ct) =>
        {
            var todos = await store.GetAllAsync(ct);
            var responses = todos.Select(MapToResponse).ToList();
            return Results.Ok(responses);
        })
        .WithName("ListTodos")
        .WithTags("Todos")
        .Produces<List<TodoResponse>>();
    }

    public static void MapUpdateTodo(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/todos/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateTodoRequest request,
            [FromServices] ITodoStore store,
            ILogger<Todo> logger,
            CancellationToken ct) =>
        {
            logger.LogInformation("Updating todo {TodoId}", id);

            var todo = await store.GetByIdAsync(id, ct);

            if (todo is null)
            {
                return Results.Problem(
                    ProblemDetailsExtensions.NotFound("Todo", id.ToString()));
            }

            todo.Update(request.Title, request.Description, request.IsCompleted);
            await store.UpdateAsync(todo, ct);

            logger.LogInformation("Updated todo {TodoId}", id);

            return Results.Ok(MapToResponse(todo));
        })
        .WithName("UpdateTodo")
        .WithTags("Todos")
        .Produces<TodoResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }

    public static void MapDeleteTodo(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/todos/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ITodoStore store,
            ILogger<Todo> logger,
            CancellationToken ct) =>
        {
            logger.LogInformation("Deleting todo {TodoId}", id);

            var deleted = await store.DeleteAsync(id, ct);

            if (!deleted)
            {
                return Results.Problem(
                    ProblemDetailsExtensions.NotFound("Todo", id.ToString()));
            }

            logger.LogInformation("Deleted todo {TodoId}", id);

            return Results.NoContent();
        })
        .WithName("DeleteTodo")
        .WithTags("Todos")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static TodoResponse MapToResponse(Todo todo) =>
        new(todo.Id, todo.Title, todo.Description, todo.IsCompleted, todo.CreatedAt, todo.CompletedAt);
}
