using RulesEngine.Api.DTOs;
using RulesEngine.Core.Entities;
using RulesEngine.Core.Interfaces;

namespace RulesEngine.Api.Endpoints
{
    public static class WorkflowEndpoints
    {
        public static void MapWorkflowEndpoints(this WebApplication app)
        {
            RouteGroupBuilder group = app.MapGroup("/workflows").WithTags("Workflows");

            group.MapGet("/", async (IWorkflowRepository repo, CancellationToken ct) =>
            {
                List<WorkflowDefinition> workflows = await repo.GetAllAsync(ct);
                IEnumerable<WorkflowResponse> response = workflows.Select(ToResponse);
                return Results.Ok(response);
            });

            group.MapGet("/{name}", async (string name, IWorkflowRepository repo, CancellationToken ct) =>
            {
                WorkflowDefinition? workflow = await repo.GetByNameAsync(name, ct);
                return workflow is null
                    ? Results.NotFound(new { message = $"Workflow '{name}' não encontrado." })
                    : Results.Ok(ToResponse(workflow));
            });

            group.MapPost("/", async (CreateWorkflowRequest request, IWorkflowRepository repo, CancellationToken ct) =>
            {
                if (await repo.ExistsAsync(request.Name, ct))
                    return Results.Conflict(new { message = $"Workflow '{request.Name}' já existe." });

                WorkflowDefinition workflow = new()
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    WorkflowJson = request.WorkflowJson,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await repo.AddAsync(workflow, ct);
                return Results.Created($"/workflows/{workflow.Name}", ToResponse(workflow));
            });

            group.MapPut("/{name}", async (string name, CreateWorkflowRequest request, IWorkflowRepository repo, CancellationToken ct) =>
            {
                WorkflowDefinition? workflow = await repo.GetByNameAsync(name, ct);
                if (workflow is null)
                    return Results.NotFound(new { message = $"Workflow '{name}' não encontrado." });

                workflow.WorkflowJson = request.WorkflowJson;
                workflow.UpdatedAt = DateTime.UtcNow;

                await repo.UpdateAsync(workflow, ct);
                return Results.Ok(ToResponse(workflow));
            });
        }

        private static WorkflowResponse ToResponse(WorkflowDefinition w)
        {
            return new(w.Id, w.Name, w.WorkflowJson, w.CreatedAt, w.UpdatedAt);
        }
    }
}
