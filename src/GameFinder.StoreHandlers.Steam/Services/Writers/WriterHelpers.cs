
using System;
using System.Collections.Generic;
using System.Globalization;
using ValveKeyValue;

namespace GameCollector.StoreHandlers.Steam.Services;

internal static class WriterHelpers
{
    internal static void AddValue<TValue>(this KVObject collection, string name, TValue value, TValue defaultValue)
        where TValue : notnull
    {
        if (value.Equals(defaultValue)) return;
        collection.Add(name, ConvertToString(value));
    }

    internal static void AddDictionary<TKey, TValue>(this KVObject collection, string name, IReadOnlyDictionary<TKey, TValue> dictionary, TValue defaultValue)
        where TKey : notnull
        where TValue : notnull
    {
        if (dictionary.Count == 0) return;

        var children = KVObject.ListCollection();
        foreach (var kv in dictionary)
        {
            children.AddValue(kv.Key.ToString()!, kv.Value, defaultValue);
        }

        collection.Add(name, children);
    }

    private static string ConvertToString<TValue>(TValue value)
    {
        if (value is null) throw new ArgumentNullException(nameof(value));

        return value is IFormattable formattable
            ? formattable.ToString(null, CultureInfo.InvariantCulture)
            : value.ToString() ?? throw new ArgumentException($"Doesn't have a ToString: {typeof(TValue)}", nameof(value));
    }
}
