using FnafhsSchoolNews.Api.Shared.Application.Persistence;
using FnafhsSchoolNews.Api.Shared.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FnafhsSchoolNews.Api.Shared.Infrastructure.Persistence;

public sealed class PostgresModuleDocumentStore(ModuleDbContext db) : IModuleDocumentStore
{
    private static ModuleDocument Map(ModuleRow row) => new(row.Id, row.Json, row.Version);
    public async Task<ModuleDocument?> FindAsync(string scope, Guid id, CancellationToken ct)
    {
        var row = await db.Documents.AsNoTracking().SingleOrDefaultAsync(d => d.Scope == scope && d.Id == id, ct);
        return row is null ? null : Map(row);
    }
    public async Task<IReadOnlyList<ModuleDocument>> ListAsync(string scope, int offset, int limit, CancellationToken ct) =>
        (await db.Documents.AsNoTracking().Where(d => d.Scope == scope).OrderBy(d => d.Id).Skip(offset).Take(limit).ToArrayAsync(ct)).Select(Map).ToArray();
    public async Task<ModuleDocument?> FindClaimAsync(string scope, Guid member, CancellationToken ct)
    {
        var claim = await db.Claims.AsNoTracking().SingleOrDefaultAsync(c => c.Scope == scope && c.Member == member, ct);
        return claim is null ? null : await FindAsync(scope, claim.DocumentId, ct);
    }
    public async Task SaveAsync(string scope, Guid id, string json, long expectedVersion, IReadOnlyList<Guid> exclusiveMembers, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            var row = await db.Documents.SingleOrDefaultAsync(d => d.Scope == scope && d.Id == id, ct);
            if ((row?.Version ?? 0) != expectedVersion) throw new ConflictException("Los datos cambiaron. Recarga la página.");
            if (row is null) { row = new ModuleRow { Scope = scope, Id = id }; db.Documents.Add(row); }
            row.Json = json;
            row.Version = expectedVersion + 1;
            await db.SaveChangesAsync(ct);
            await db.Claims.Where(c => c.Scope == scope && c.DocumentId == id).ExecuteDeleteAsync(ct);
            db.Claims.AddRange(exclusiveMembers.Distinct().Select(member => new ModuleClaim { Scope = scope, Member = member, DocumentId = id }));
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateConcurrencyException) { throw new ConflictException("Los datos cambiaron. Recarga la página."); }
        catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: "23505" })
        { throw new ConflictException("La operación compite con otro cambio o un integrante ya pertenece a otra banda."); }
    }
    public async Task DeleteAsync(string scope, Guid id, long expectedVersion, CancellationToken ct)
    {
        var count = await db.Documents.Where(d => d.Scope == scope && d.Id == id && d.Version == expectedVersion).ExecuteDeleteAsync(ct);
        if (count != 1) throw new ConflictException("Los datos cambiaron. Recarga la página.");
    }
}
