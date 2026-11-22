using Newtonsoft.Json;
using Tahsilat.NET.Models.Enums;

namespace Tahsilat.NET.Models.Responses
{
    /// <summary>
    /// Result of <c>POST subscriptions/{id}/cancel</c>: the subscription as it
    /// stands after the call.
    /// </summary>
    public class SubscriptionCancellation
    {
        [JsonProperty("subscription_id")]
        public long SubscriptionId { get; set; }

        /// <summary>
        /// Status after the call; <see cref="SubscriptionStatus.Cancelled"/> (3) on success.
        /// </summary>
        [JsonProperty("status")]
        public int Status { get; set; }

        /// <summary>
        /// Status as text: "cancelled".
        /// </summary>
        [JsonProperty("status_text")]
        public string StatusText { get; set; }

        /// <summary>
        /// When the subscription was cancelled (ISO 8601). Cancelling an already
        /// cancelled subscription returns the date of the first cancellation.
        /// </summary>
        [JsonProperty("cancelled_at")]
        public string CancelledAt { get; set; }

        /// <summary>
        /// True when <see cref="Status"/> is <see cref="SubscriptionStatus.Cancelled"/>.
        /// </summary>
        public bool IsCancelled()
        {
            return Status == (int)SubscriptionStatus.Cancelled;
        }
    }
}
