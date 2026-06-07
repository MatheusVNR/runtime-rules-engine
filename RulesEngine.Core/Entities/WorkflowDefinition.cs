namespace RulesEngine.Core.Entities
{
    public class WorkflowDefinition
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string WorkflowJson { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
