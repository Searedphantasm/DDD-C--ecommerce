using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DDD_Ecomerce.Inventory.Application.Ports;

namespace DDD_Ecomerce.Inventory.Infrastructure;

public sealed class InProcessEventBus : IEventPublisher
{
    private readonly ConcurrentDictionary<Type, List<Func<object, Task>>> _subscriptions = new();

    public Task Publish<TEvent>(TEvent @event) where TEvent : notnull
    {
        if (_subscriptions.TryGetValue(typeof(TEvent), out var handlers))
        {
            List<Func<object, Task>> snapshot;
            lock (handlers)
            {
                snapshot = handlers.ToList();
            }

            return Task.WhenAll(snapshot.Select(handler => handler(@event)));
        }

        return Task.CompletedTask;
    }

    public void Subscribe<TEvent>(Func<TEvent, Task> handler) where TEvent : notnull
    {
        var handlers = _subscriptions.GetOrAdd(typeof(TEvent), _ => new List<Func<object, Task>>());
        lock (handlers)
        {
            handlers.Add(evt => handler((TEvent)evt));
        }
    }
}
