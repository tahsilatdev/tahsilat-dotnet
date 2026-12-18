using Newtonsoft.Json;

namespace Tahsilat.NET.Models.Common
{
    /// <summary>
    /// A note kept on a customer in the panel.
    /// </summary>
    public class CustomerNote
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("merchant_id")]
        public long? MerchantId { get; set; }

        [JsonProperty("customer_id")]
        public long? CustomerId { get; set; }

        [JsonProperty("note")]
        public string Note { get; set; }

        [JsonProperty("created_by")]
        public long? CreatedBy { get; set; }

        [JsonProperty("updated_by")]
        public long? UpdatedBy { get; set; }

        [JsonProperty("created_by_name")]
        public string CreatedByName { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }

        [JsonProperty("formatted_created_at")]
        public string FormattedCreatedAt { get; set; }
    }
}
