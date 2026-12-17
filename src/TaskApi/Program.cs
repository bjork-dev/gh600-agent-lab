using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using TaskApi;

var app = Program.CreateApp(args);
app.Run();

public partial class Program
{
    public static WebApplication CreateApp(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddSingleton<TaskStore>();
        var app = builder.Build();

        app.MapGet("/", () => "Hello World!");

        app.MapPost("/tasks", (CreateTaskRequest request, TaskStore store) =>
        {
            var rawPriority = request.Priority.ValueKind switch
            {
                JsonValueKind.Undefined => "Medium",
                JsonValueKind.String => request.Priority.GetString(),
                _ => null
            };
            if (string.IsNullOrWhiteSpace(request.Title) ||
                !TryParsePriority(rawPriority, out var priority))
            {
                return Results.BadRequest();
            }

            var task = store.Add(request.Title, priority);
            return Results.Json(task, statusCode: StatusCodes.Status201Created);
        });

        app.MapGet("/tasks", (HttpRequest request, TaskStore store) =>
        {
            string? priority = null;
            if (request.Query.TryGetValue("priority", out var values))
            {
                if (values.Count != 1 || !TryParsePriority(values[0], out priority))
                {
                    return Results.BadRequest();
                }
            }

            return Results.Ok(store.GetAll(priority));
        });

        return app;
    }

    private static bool TryParsePriority(string? value, [NotNullWhen(true)] out string? priority)
    {
        priority = value?.ToLowerInvariant() switch
        {
            "low" => "Low",
            "medium" => "Medium",
            "high" => "High",
            _ => null
        };
        return priority is not null;
    }
}
