using System;


namespace UIDynamicEffect.Runtime
{
    public interface IEventErrorHandler
    {
        void HandleError(EventID id, Exception ex, Delegate handler);
    }

    public sealed class EventErrorHandler : IEventErrorHandler
    {
        public void HandleError(EventID id, Exception ex, Delegate handler)
        {
            Log.Err($"[EventDispatcher] EventID {id} {handler.Method.Name} Exception: {ex}");
        }
    }
}