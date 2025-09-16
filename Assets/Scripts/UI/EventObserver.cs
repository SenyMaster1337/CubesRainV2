using System;
using System.Collections.Generic;

public interface IObserverPublisher<T>
{
    void Publish(T eventData);
}

public interface IObserverSubscriber<T>
{
    void Subscribe(Action<T> callback);
    void Unsubscribe(Action<T> callback);
}

public class EventObserver<T> : IObserverSubscriber<T>, IObserverPublisher<T>
{
    private readonly List<Action<T>> _subscribers = new List<Action<T>>();

    public void Subscribe(Action<T> callback)
    {
        if(_subscribers.Contains(callback) == false)
        {
            _subscribers.Add(callback);
        }
    }

    public void Unsubscribe(Action<T> callback)
    {
        if(_subscribers.Contains(callback) == false)
        {
            _subscribers.Remove(callback);
        }
    }

    public void Publish(T eventData)
    {
        foreach (Action<T> callback in _subscribers)
        {
            callback?.Invoke(eventData);
        }
    }
}
