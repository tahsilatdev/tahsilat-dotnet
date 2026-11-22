using System;
using System.Collections.Generic;

namespace Tahsilat.NET.Models.Common
{
    /// <summary>
    /// Shared implementation of the GetMetadataValue / GetMetadataAsDictionary
    /// extension methods on transaction results, webhook events and the
    /// transaction's customer block.
    /// </summary>
    internal static class MetadataLookup
    {
        /// <summary>
        /// Entries as key => value. Never null: an absent or empty list gives an
        /// empty dictionary. Keys are compared ordinally (the API only allows
        /// lowercase keys); if a key repeats, the last entry wins.
        /// </summary>
        public static Dictionary<string, string> ToDictionary(IEnumerable<MetadataEntry> metadata)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);

            if (metadata == null)
                return result;

            foreach (var entry in metadata)
            {
                if (entry == null || string.IsNullOrEmpty(entry.Key))
                    continue;

                result[entry.Key] = entry.Value;
            }

            return result;
        }

        /// <summary>
        /// Value stored under <paramref name="key"/>, or
        /// <paramref name="defaultValue"/> when the key is absent or its value is null.
        /// </summary>
        public static string Value(IEnumerable<MetadataEntry> metadata, string key, string defaultValue)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));

            string value;
            return ToDictionary(metadata).TryGetValue(key, out value) && value != null
                ? value
                : defaultValue;
        }
    }
}
