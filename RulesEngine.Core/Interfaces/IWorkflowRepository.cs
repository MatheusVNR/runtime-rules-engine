using RulesEngine.Core.Entities;

namespace RulesEngine.Core.Interfaces
{
    public interface IWorkflowRepository
    {
        Task<WorkflowDefinition?> GetByNameAsync(string name, CancellationToken ct = default);
        Task<List<WorkflowDefinition>> GetAllAsync(CancellationToken ct = default);
        Task AddAsync(WorkflowDefinition workflow, CancellationToken ct = default);
        Task UpdateAsync(WorkflowDefinition workflow, CancellationToken ct = default);
        Task<bool> ExistsAsync(string name, CancellationToken ct = default);
    }
}