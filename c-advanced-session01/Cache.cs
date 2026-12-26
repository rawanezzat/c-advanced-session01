using System;
using System.Collections.Generic;

class Cache<TKey, TValue>
{
    Dictionary<TKey, TValue> items = new Dictionary<TKey, TValue>();
    Dictionary<TKey, DateTime> expiration = new Dictionary<TKey, DateTime>();

    public void Add(TKey key, TValue value, int seconds)
    {
        items[key] = value;
        expiration[key] = DateTime.Now.AddSeconds(seconds);
    }

    public TValue Get(TKey key)
    {
        if (Contains(key))
            return items[key];

        return default(TValue);
    }

    public void Remove(TKey key)
    {
        items.Remove(key);
        expiration.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
            return false;

        if (DateTime.Now >= expiration[key])
        {
            Remove(key);
            return false;
        }

        return true;
    }
}