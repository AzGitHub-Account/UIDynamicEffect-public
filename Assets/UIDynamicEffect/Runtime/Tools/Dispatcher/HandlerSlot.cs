using System;
using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    internal sealed class HandlerSlot
    {
        private readonly List<Subscription> _list = new();
        public Subscription[] Snapshot = Array.Empty<Subscription>();

        public void Add(Subscription sub)
        {
            _list.Add(sub);
            _list.Sort((x, y) => y.Priority.CompareTo(x.Priority));
            Snapshot = _list.ToArray();
        }

        public bool Remove(Subscription sub)
        {
            if (!_list.Remove(sub)) return false;
            Snapshot = _list.ToArray();
            return true;
        }

        public int RemoveWhere(Func<Subscription, bool> predicate)
        {
            int removed = _list.RemoveAll(s => predicate(s));
            if (removed > 0) Snapshot = _list.ToArray();
            return removed;
        }

        public int Count => _list.Count;
    }
}