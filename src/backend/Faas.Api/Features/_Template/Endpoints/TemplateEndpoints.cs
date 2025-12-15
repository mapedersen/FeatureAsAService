using Faas.Api.Common.Errors;
using Faas.Api.Features._Template.Contracts;
using Faas.Api.Features._Template.Domain;
using Faas.Api.Features._Template.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace Faas.Api.Features._Template.Endpoints;

/// <summary>
/// Endpoint definitions for template resources.
/// Each method maps a single endpoint following the vertical slice pattern.
/// </summary>
public static class TemplateEndpoints
{
    public static void MapCreateTemplate(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/templates", async (
            [FromBody] CreateTemplateRequest request,
            [FromServices] ITemplateStore store,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.Problem(
                    ProblemDetailsExtensions.ValidationError(
                        "Validation failed",
                        new Dictionary<string, string[]>
                        {
                            ["name"] = ["Name is required"]
                        }));
            }

            var entity = TemplateEntity.Create(request.Name, request.Description);
            await store.CreateAsync(entity, ct);

            var response = MapToResponse(entity);
            return Results.Created($"/api/templates/{entity.Id}", response);
        })
        .WithName("CreateTemplate")
        .WithTags("Templates")
        .Produces<TemplateResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    public static void MapGetTemplate(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/templates/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ITemplateStore store,
            CancellationToken ct) =>
        {
            var entity = await store.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return Results.Problem(
                    ProblemDetailsExtensions.NotFound("Template", id.ToString()));
            }

            return Results.Ok(MapToResponse(entity));
        })
        .WithName("GetTemplate")
        .WithTags("Templates")
        .Produces<TemplateResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }

    public static void MapListTemplates(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/templates", async (
            [FromServices] ITemplateStore store,
            CancellationToken ct) =>
        {
            var entities = await store.GetAllAsync(ct);
            var responses = entities.Select(MapToResponse).ToList();
            return Results.Ok(responses);
        })
        .WithName("ListTemplates")
        .WithTags("Templates")
        .Produces<List<TemplateResponse>>();
    }

    public static void MapUpdateTemplate(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/templates/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateTemplateRequest request,
            [FromServices] ITemplateStore store,
            CancellationToken ct) =>
        {
            var entity = await store.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return Results.Problem(
                    ProblemDetailsExtensions.NotFound("Template", id.ToString()));
            }

            entity.Update(request.Name, request.Description);
            await store.UpdateAsync(entity, ct);

            return Results.Ok(MapToResponse(entity));
        })
        .WithName("UpdateTemplate")
        .WithTags("Templates")
        .Produces<TemplateResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static TemplateResponse MapToResponse(TemplateEntity entity) =>
        new(entity.Id, entity.Name, entity.Description, entity.CreatedAt, entity.UpdatedAt);
}
