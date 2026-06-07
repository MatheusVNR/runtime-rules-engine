using RulesEngine.Api.DTOs;
using RulesEngine.Core.Entities;
using RulesEngine.Core.Interfaces;
using System.Text.Json;

namespace RulesEngine.Api.Endpoints
{
    public static class EvaluateEndpoints
    {
        public static void MapEvaluateEndpoints(this WebApplication app)
        {
            app.MapPost("/evaluate/{workflowName}", async (string workflowName, JsonElement payload, IWorkflowRepository repo, IRuleEvaluator evaluator, CancellationToken ct) =>
            {
                WorkflowDefinition? definition = await repo.GetByNameAsync(workflowName, ct);
                if (definition is null)
                    return Results.NotFound(new { message = $"Workflow '{workflowName}' não encontrado." });

                List<RuleResultItem> results = await evaluator.EvaluateAsync(definition, payload, ct);

                return Results.Ok(new EvaluateResponse(
                    WorkflowName: workflowName,
                    EvaluatedAt: DateTime.UtcNow,
                    Results: results
                ));

            }).WithTags("Evaluate");
        }
    }
}