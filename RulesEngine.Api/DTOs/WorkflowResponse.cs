namespace RulesEngine.Api.DTOs
{
    public record WorkflowResponse(Guid Id, string Name, string WorkflowJson, DateTime CreatedAt, DateTime UpdatedAt);
}