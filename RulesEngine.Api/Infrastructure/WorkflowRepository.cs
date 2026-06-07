using Microsoft.EntityFrameworkCore;
using RulesEngine.Core.Entities;
using RulesEngine.Core.Interfaces;

namespace RulesEngine.Api.Infrastructure
{
    public class WorkflowRepository : IWorkflowRepository
    {
        private readonly AppDbContext _db;

        public WorkflowRepository(AppDbContext db)
        {
            _db = db;
        }


        public Task<WorkflowDefinition?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            return _db.Workflows.FirstOrDefaultAsync(w => w.Name == name, ct);
        }

        public Task<List<WorkflowDefinition>> GetAllAsync(CancellationToken ct = default)
        {
            return _db.Workflows.OrderBy(w => w.Name).ToListAsync(ct);
        }

        public async Task AddAsync(WorkflowDefinition workflow, CancellationToken ct = default)
        {
            _db.Workflows.Add(workflow);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(WorkflowDefinition workflow, CancellationToken ct = default)
        {
            _db.Workflows.Update(workflow);
            await _db.SaveChangesAsync(ct);
        }

        public Task<bool> ExistsAsync(string name, CancellationToken ct = default)
        {
            return _db.Workflows.AnyAsync(w => w.Name == name, ct);
        }
    }
}