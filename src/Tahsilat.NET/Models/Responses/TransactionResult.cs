using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tahsilat.NET.Models.Common;
using Tahsilat.NET.Models.Enums;

namespace Tahsilat.NET.Models.Responses
{
    public class TransactionResult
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

        [JsonProperty("formatted_amount")]
        public string FormattedAmount { get; set; }

        [JsonProperty("charged_amount")]
        public long? ChargedAmount { get; set; }

        [JsonProperty("formatted_charged_amount")]
        public string FormattedChargedAmount { get; set; }

        /// <summary>
        /// Subscription this transaction belongs to; null for ordinary payments.
        /// Recurring charges arrive as separate transactions with their own
        /// transaction_id and an increasing <see cref="SubscriptionInfo.CycleNumber"/>.
        /// </summary>
        [JsonProperty("subscription")]
        public SubscriptionInfo Subscription { get; set; }

        /// <summary>
        /// Customer the payment was made by; null when the transaction has no
        /// customer or the customer was deleted afterwards. Its
        /// <see cref="TransactionCustomer.Metadata"/> is the customer record's
        /// metadata and is separate from <see cref="Metadata"/> above.
        /// </summary>
        [JsonProperty("customer")]
        public TransactionCustomer Customer { get; set; }

        public decimal GetChargedAmountDecimal()
        {
            return (ChargedAmount.HasValue ? ChargedAmount.Value : Amount) / 100m;
        }
    }
}
