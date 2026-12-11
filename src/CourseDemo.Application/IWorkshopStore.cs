using CourseDemo.Domain;

namespace CourseDemo.Application;

/// <summary>Контракт зберігання, потрібний сценаріям Application.</summary>
public interface IWorkshopStore
{
    Task<IReadOnlyList<Workshop>> List(CancellationToken ct);
    Task<Workshop?> Find(Guid id, CancellationToken ct);
    Task Add(Workshop workshop, CancellationToken ct);
    Task Save(CancellationToken ct);
}
