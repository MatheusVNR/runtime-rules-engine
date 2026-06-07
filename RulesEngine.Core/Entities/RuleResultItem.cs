namespace RulesEngine.Core.Entities
{
    public class RuleResultItem
    {
        public string RuleName { get; set; } = default!;
        public bool Passed { get; set; }
        public string? Message { get; set; }
    }
}
