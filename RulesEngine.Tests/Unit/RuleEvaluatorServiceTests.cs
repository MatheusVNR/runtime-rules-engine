using RulesEngine.Core.Entities;
using RulesEngine.Core.Services;
using System.Text.Json;
using Xunit;

namespace RulesEngine.Tests.Unit
{
    public class RuleEvaluatorServiceTests
    {
        private readonly RuleEvaluatorService _sut = new();

        private static WorkflowDefinition BuildDefinition(string name, string rulesJson)
        {
            return new()
            {
                Id = Guid.NewGuid(),
                Name = name,
                WorkflowJson = $@"[{{
                    ""WorkflowName"": ""{name}"",
                    ""Rules"": {rulesJson}
                }}]",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        [Fact]
        public async Task Evaluate_WhenRulePasses_ReturnsPassed()
        {
            WorkflowDefinition definition = BuildDefinition("teste", @"[{
                ""RuleName"": ""ClienteGold"",
                ""Expression"": ""input.GetProperty(\""tier\"").GetString() == \""gold\"""",
                ""SuccessEvent"": ""desconto_15""
            }]");

            JsonElement payload = JsonSerializer.Deserialize<JsonElement>(@"{""tier"": ""gold""}");

            List<RuleResultItem> results = await _sut.EvaluateAsync(definition, payload);

            Assert.Single(results);
            Assert.True(results[0].Passed);
            Assert.Equal("desconto_15", results[0].Message);
        }

        [Fact]
        public async Task Evaluate_WhenRuleFails_ReturnsNotPassed()
        {
            WorkflowDefinition definition = BuildDefinition("teste", @"[{
                ""RuleName"": ""ClienteGold"",
                ""Expression"": ""input.GetProperty(\""tier\"").GetString() == \""gold\"""",
                ""SuccessEvent"": ""desconto_15""
            }]");

            JsonElement payload = JsonSerializer.Deserialize<JsonElement>(@"{""tier"": ""silver""}");

            List<RuleResultItem> results = await _sut.EvaluateAsync(definition, payload);

            Assert.Single(results);
            Assert.False(results[0].Passed);
        }

        [Fact]
        public async Task Evaluate_WithMultipleRules_ReturnsAllResults()
        {
            WorkflowDefinition definition = BuildDefinition("desconto", @"[
                {
                    ""RuleName"": ""RegraA"",
                    ""Expression"": ""1 == 1"",
                    ""SuccessEvent"": ""evento_a""
                },
                {
                    ""RuleName"": ""RegraB"",
                    ""Expression"": ""1 == 2"",
                    ""SuccessEvent"": ""evento_b""
                }
            ]");

            JsonElement payload = JsonSerializer.Deserialize<JsonElement>(@"{}");

            List<RuleResultItem> results = await _sut.EvaluateAsync(definition, payload);

            Assert.Equal(2, results.Count);
            Assert.True(results.First(r => r.RuleName == "RegraA").Passed);
            Assert.False(results.First(r => r.RuleName == "RegraB").Passed);
        }
    }
}
