using Faas.Api.Features.Todos.Endpoints;
using Faas.Api.Features.Todos.Persistence;

namespace Faas.Api.Features.Todos;

/// <summary>
/// Extension methods for registering the Todos feature.
/// </summary>
public static class TodosFeature
{
    /// <summary>
    /// Registers all services required by the Todos feature.
    /// </summary>
    public static IServiceCollection AddTodosFeature(this IServiceCollection services)
    {
        services.AddSingleton<ITodoStore, InMemoryTodoStore>();
        return services;
    }

    /// <summary>
    /// Maps all endpoints for the Todos feature.
    /// </summary>
    public static IEndpointRouteBuilder MapTodosFeature(this IEndpointRouteBuilder app)
    {
        TodoEndpoints.MapCreateTodo(app);
        TodoEndpoints.MapGetTodo(app);
        TodoEndpoints.MapListTodos(app);
        TodoEndpoints.MapUpdateTodo(app);
        TodoEndpoints.MapDeleteTodo(app);

        return app;
    }
}
