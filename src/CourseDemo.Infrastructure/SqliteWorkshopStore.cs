using CourseDemo.Application;
using CourseDemo.Domain;
using Microsoft.EntityFrameworkCore;

namespace CourseDemo.Infrastructure;

/// <summary>Зберігає агрегати Workshop через EF Core та SQLite.</summary>
public sealed class SqliteWorkshopStore(WorkshopDbContext db) : IWorkshopStore
{
    public async Task<IReadOnlyList<Workshop>> List(CancellationToken ct) =>
        await db.Workshops.Include(x => x.Registrations).AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public Task<Workshop?> Find(Guid id, CancellationToken ct) =>
        db.Workshops.Include(x => x.Registrations).SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task Add(Workshop workshop, CancellationToken ct)
    {
        db.Workshops.Add(workshop);
        return Task.CompletedTask;
    }

    public async Task Save(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new ConcurrentChangeException(); }
    }
}
