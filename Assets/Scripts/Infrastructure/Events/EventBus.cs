using System;
using System.Collections.Generic;

namespace Infrastructure.Events
{
	public class EventBus : IEventBus
	{
		private readonly Dictionary<Type, Delegate> _events = new();

		public void Subscribe<T>(Action<T> handler) where T : class
		{
			var eventType = typeof(T);

			if (!_events.TryAdd(eventType, handler))
			{
				_events[eventType] = Delegate.Combine(_events[eventType], handler);
			}
		}

		public void Unsubscribe<T>(Action<T> handler) where T : class
		{
			var eventType = typeof(T);

			if (_events.ContainsKey(eventType))
			{
				_events[eventType] = Delegate.Remove(_events[eventType], handler);

				if (_events[eventType] == null)
				{
					_events.Remove(eventType);
				}
			}
		}

		public void Publish<T>(T eventData) where T : class
		{
			var eventType = typeof(T);

			if (_events.TryGetValue(eventType, out var del))
			{
				(del as Action<T>)?.Invoke(eventData);
			}
		}

		public void Clear()
		{
			_events.Clear();
		}
	}
}