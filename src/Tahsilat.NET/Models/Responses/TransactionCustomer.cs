using Newtonsoft.Json;
using System.Collections.Generic;
using Tahsilat.NET.Models.Common;

namespace Tahsilat.NET.Models.Responses
{
    /// <summary>
    /// The <c>customer</c> block of a transaction result: the customer the payment
    /// was made by. Every field except <see cref="CustomerId"/> can be null; guest
    /// payments may carry no name or e-mail.
    ///
    /// Webhook events never carry this block (personal data is not sent to
    /// webhooks); query the transaction to read it.
    /// </summary>
    public class TransactionCustomer
    {
        [JsonProperty("customer_id")]
        public long CustomerId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("lastname")]
        public string LastName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone_code")]
        public string PhoneCode { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("district")]
        public string District { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("zip_code")]
        public string ZipCode { get; set; }

        /// <summary>
        /// Metadata of the CUSTOMER record, not of the transaction: the
        /// transaction's own metadata stays in <see cref="TransactionResult.Metadata"/>.
        /// An empty list when the customer has none.
        /// </summary>
        [JsonProperty("metadata")]
        public List<MetadataEntry> Metadata { get; set; }
    }
}
