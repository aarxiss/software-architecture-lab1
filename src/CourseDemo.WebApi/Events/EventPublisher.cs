using CourseDemo.Application.Events;
using Microsoft.Extensions.DependencyInjection;

namespace CourseDemo.WebApi.Events;

public sealed class EventPublisher(IServiceProvider services) : IEventPublisher
{
    public async Task Publish<TEvent>(TEvent eventData, CancellationToken ct = default) where TEvent : notnull
    {
        foreach (var handler in services.GetServices<IEventHandler<TEvent>>())
        {
            ct.ThrowIfCancellationRequested();
            await handler.Handle(eventData, ct);
        }
    }
}
