using Newtonsoft.Json;

namespace Tahsilat.NET.Models.Common
{
    /// <summary>
    /// One key/value pair of a record's metadata as returned by the API.
    /// </summary>
    public class MetadataEntry
    {
        [JsonProperty("key")]
        public string Key { get; set; } = string.Empty;

        [JsonProperty("value")]
        public string? Value { get; set; }

        /// <summary>
        /// Merchant the entry belongs to. May be null.
        /// </summary>
        [JsonProperty("merchant_id", NullValueHandling = NullValueHandling.Ignore)]
        public string? MerchantId { get; set; }

        /// <summary>
        /// When the entry was written (ISO 8601). May be null.
        /// </summary>
        [JsonProperty("created_at", NullValueHandling = NullValueHandling.Ignore)]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// When the entry was last changed (ISO 8601). May be null.
        /// </summary>
        [JsonProperty("updated_at", NullValueHandling = NullValueHandling.Ignore)]
        public string? UpdatedAt { get; set; }
    }
}
