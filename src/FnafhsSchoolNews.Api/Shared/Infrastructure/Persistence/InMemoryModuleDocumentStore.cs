using FnafhsSchoolNews.Api.Shared.Application.Persistence;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;

namespace FnafhsSchoolNews.Api.Shared.Infrastructure.Persistence;

public sealed class InMemoryModuleDocumentStore : IModuleDocumentStore
{
    private readonly object _gate = new();
    private readonly Dictionary<(string Scope, Guid Id), ModuleDocument> _documents = [];
    private readonly Dictionary<(string Scope, Guid Member), Guid> _claims = [];

    public Task<ModuleDocument?> FindAsync(string scope, Guid id, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate) return Task.FromResult(_documents.GetValueOrDefault((scope, id)));
    }
    public Task<IReadOnlyList<ModuleDocument>> ListAsync(string scope, int offset, int limit, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate) return Task.FromResult<IReadOnlyList<ModuleDocument>>(_documents.Where(d => d.Key.Scope == scope)
            .OrderBy(d => d.Key.Id).Skip(offset).Take(limit).Select(d => d.Value).ToArray());
    }
    public Task<ModuleDocument?> FindClaimAsync(string scope, Guid member, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate) return Task.FromResult(_claims.TryGetValue((scope, member), out var id)
            ? _documents.GetValueOrDefault((scope, id)) : null);
    }
    public Task SaveAsync(string scope, Guid id, string json, long expectedVersion, IReadOnlyList<Guid> exclusiveMembers, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if ((_documents.GetValueOrDefault((scope, id))?.Version ?? 0) != expectedVersion)
                throw new ConflictException("Los datos cambiaron. Recarga antes de intentarlo otra vez.");
            if (exclusiveMembers.Any(member => _claims.TryGetValue((scope, member), out var owner) && owner != id))
                throw new ConflictException("Un integrante ya pertenece a otra banda.");
            foreach (var key in _claims.Where(c => c.Key.Scope == scope && c.Value == id).Select(c => c.Key).ToArray()) _claims.Remove(key);
            foreach (var member in exclusiveMembers) _claims[(scope, member)] = id;
            _documents[(scope, id)] = new ModuleDocument(id, json, expectedVersion + 1);
        }
        return Task.CompletedTask;
    }
    public Task DeleteAsync(string scope, Guid id, long expectedVersion, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (_documents.GetValueOrDefault((scope, id))?.Version != expectedVersion) throw new ConflictException("Los datos cambiaron.");
            _documents.Remove((scope, id));
            foreach (var key in _claims.Where(c => c.Key.Scope == scope && c.Value == id).Select(c => c.Key).ToArray()) _claims.Remove(key);
        }
        return Task.CompletedTask;
    }
}
