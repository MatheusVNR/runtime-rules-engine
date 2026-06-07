using RulesEngine.Core.Entities;

namespace RulesEngine.Api.DTOs
{
    public record EvaluateResponse(string WorkflowName, DateTime EvaluatedAt, List<RuleResultItem> Results);
}