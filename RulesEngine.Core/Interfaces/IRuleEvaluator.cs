using RulesEngine.Core.Entities;
using System.Text.Json;

namespace RulesEngine.Core.Interfaces
{
    public interface IRuleEvaluator
    {
        Task<List<RuleResultItem>> EvaluateAsync(WorkflowDefinition definition, JsonElement payload, CancellationToken ct = default);
    }
}
