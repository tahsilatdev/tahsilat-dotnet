using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using Tahsilat.NET.Models.Common;
using Tahsilat.NET.Models.Enums;

namespace Tahsilat.NET.Webhooks
{
    public class WebhookEvent
    {
        [JsonProperty("transaction_id")]
        public long TransactionId { get; set; }

        /// <summary>
        /// Amount in minor units (kuruş). long: the API allows up to
        /// 100,000,000,000 kuruş, which does not fit in an int.
        /// </summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; }

        [JsonProperty("installment_count")]
        public int InstallmentCount { get; set; }
        [JsonProperty("payment_status")]
        public int PaymentStatus { get; set; }

        [JsonProperty("payment_status_text")]
        public string PaymentStatusText { get; set; }

        [JsonProperty("transaction_status")]
        public int TransactionStatus { get; set; }

        [JsonProperty("transaction_status_text")]
        public string TransactionStatusText { get; set; }
        [JsonProperty("transaction_message")]
        public string TransactionMessage { get; set; }
        [JsonProperty("transaction_code")]
        public string TransactionCode { get; set; }
        [JsonProperty("payment_method")]
        public int PaymentMethod { get; set; }
        [JsonProperty("payment_method_text")]
        public string PaymentMethodText { get; set; }
        [JsonProperty("pre_auth")]
        public bool PreAuth { get; set; }
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        [JsonProperty("start_at")]
        public string StartAt { get; set; }
        [JsonProperty("end_at")]
        public string EndAt { get; set; }
        [JsonProperty("metadata")]
        public List<MetadataEntry> Metadata { get; set; }

        /// <summary>
        /// Human-readable amount, e.g. "200.00".
        /// </summary>
        [JsonProperty("formatted_amount")]
        public string FormattedAmount { get; set; }

        /// <summary>
        /// Subscription this transaction belongs to; null for ordinary payments.
        /// The status reflects the subscription at delivery time, so a late webhook
        /// may carry an older status than a fresh transaction query would.
        /// </summary>
        [JsonProperty("subscription")]
        public SubscriptionInfo Subscription { get; set; }
    }
}
