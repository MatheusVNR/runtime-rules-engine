using RulesEngine.Core.Entities;
using RulesEngine.Core.Interfaces;
using RulesEngine.Models;
using System.Text.Json;

namespace RulesEngine.Core.Services
{
    public class RuleEvaluatorService : IRuleEvaluator
    {
        public RuleEvaluatorService() 
        {
        }

        public async Task<List<RuleResultItem>> EvaluateAsync(WorkflowDefinition definition, JsonElement payload, CancellationToken ct = default)
        {
            Workflow[] workflows = JsonSerializer.Deserialize<Workflow[]>(definition.WorkflowJson)
                ?? throw new InvalidOperationException("WorkflowJson inválido ou vazio.");

            RulesEngine engine = new(workflows);
            RuleParameter input = new("input", payload);

            List<RuleResultTree> results = await engine.ExecuteAllRulesAsync(definition.Name, input);

            return results
                .Select(r => new RuleResultItem
                {
                    RuleName = r.Rule.RuleName,
                    Passed = r.IsSuccess,
                    Message = r.IsSuccess ? r.Rule.SuccessEvent : r.ExceptionMessage
                })
                .ToList();
        }
    }
}
