using FnafhsSchoolNews.Api.Shared.Domain.Exceptions;
using FnafhsSchoolNews.Api.Shared.Domain.Validation;


namespace FnafhsSchoolNews.Api.Bands.Domain.Models;

public sealed record MusicalRole(string Key, string Icon, string Name);
public sealed record RoleFamily(string Key, string Name, MusicalRole[] Roles);
public sealed record BandMember(Guid UserId, string Role, DateTimeOffset JoinedAt);
public sealed record JoinRequest(Guid Id, Guid UserId, string Role, string Status, DateTimeOffset CreatedAt);
public sealed record BandDraft(string Name, string? Description, string Genre, string? SocialUrl, string? AvatarUrl, int MaxMembers, bool IsOpen, string[]? Seeking);
public sealed record SchoolBand(Guid Id, Guid LeaderId, string Name, string Description, string Genre, string? SocialUrl,
    string? AvatarUrl, int MaxMembers, bool IsOpen, string[] Seeking, BandMember[] Members, JoinRequest[] Requests, DateTimeOffset CreatedAt)
{
    public static SchoolBand Create(Guid actor, BandDraft draft, string role, IReadOnlyList<RoleFamily> families, IReadOnlyList<string> genres, DateTimeOffset now)
    {
        ValidateRole(role, families);
        return new SchoolBand(Guid.NewGuid(), actor, "", "", "", null, null, 2, true, [], [new(actor, role, now)], [], now)
            .Edit(actor, draft, families, genres);
    }
    public SchoolBand Edit(Guid actor, BandDraft draft, IReadOnlyList<RoleFamily> families, IReadOnlyList<string> genres)
    {
        RequireLeader(actor);
        var name = (draft.Name ?? "").Trim(); var description = (draft.Description ?? "").Trim();
        if (name.Length is < 3 or > 40 || description.Length > 600) throw new DomainException("La banda necesita un nombre de 3 a 40 caracteres y una descripción de hasta 600.");
        if (draft.MaxMembers is < 2 or > 12 || draft.MaxMembers < Members.Length) throw new DomainException("La capacidad debe estar entre 2 y 12 y cubrir los integrantes actuales.");
        if (!genres.Contains(draft.Genre)) throw new DomainException("Elige un género del catálogo.");
        var seeking = (draft.Seeking ?? []).Distinct().ToArray();
        foreach (var role in seeking) ValidateRole(role, families);
        return this with
        {
            Name = name,
            Description = description,
            Genre = draft.Genre,
            SocialUrl = WebAddress.Optional(draft.SocialUrl),
            AvatarUrl = WebAddress.Optional(draft.AvatarUrl),
            MaxMembers = draft.MaxMembers,
            IsOpen = draft.IsOpen,
            Seeking = seeking
        };
    }
    public SchoolBand Request(Guid actor, string role, IReadOnlyList<RoleFamily> families, DateTimeOffset now)
    {
        ValidateRole(role, families);
        if (!IsOpen || Members.Length >= MaxMembers) throw new DomainException("Esta banda no está reclutando.");
        if (Members.Any(m => m.UserId == actor) || Requests.Any(r => r.UserId == actor && r.Status == "pending")) throw new DomainException("Ya eres integrante o tienes una solicitud pendiente.");
        if (Requests.Count(r => r.Status == "pending") >= 100) throw new DomainException("La banda tiene demasiadas solicitudes pendientes.");
        return this with { Requests = [.. Requests.Where(r => r.UserId != actor), new(Guid.NewGuid(), actor, role, "pending", now)] };
    }
    public SchoolBand Review(Guid actor, Guid requestId, bool accept, DateTimeOffset now)
    {
        RequireLeader(actor);
        var request = Requests.SingleOrDefault(r => r.Id == requestId) ?? throw new DomainException("No se encontró la solicitud.");
        if (request.Status != "pending") throw new DomainException("La solicitud ya fue revisada.");
        if (accept && Members.Length >= MaxMembers) throw new DomainException("La banda está completa.");
        return this with
        {
            Requests = Requests.Select(r => r.Id == requestId ? r with { Status = accept ? "accepted" : "rejected" } : r).ToArray(),
            Members = accept ? [.. Members, new(request.UserId, request.Role, now)] : Members
        };
    }
    public SchoolBand Leave(Guid actor)
    {
        if (actor == LeaderId) throw new DomainException("El líder debe disolver la banda antes de salir.");
        return this with { Members = Members.Where(m => m.UserId != actor).ToArray(), Requests = Requests.Where(r => r.UserId != actor).ToArray() };
    }
    public void RequireLeader(Guid actor) { if (actor != LeaderId) throw new DomainException("Solo el líder puede modificar la banda."); }
    private static void ValidateRole(string role, IReadOnlyList<RoleFamily> families)
    { if (!families.Any(f => f.Roles.Any(r => r.Key == role))) throw new DomainException("Elige un instrumento o especialidad válido."); }
}
