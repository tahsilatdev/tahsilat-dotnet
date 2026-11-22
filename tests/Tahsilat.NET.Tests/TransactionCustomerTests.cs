using System.Net;
using Newtonsoft.Json;
using Tahsilat.NET.Extensions;
using Tahsilat.NET.Models.Responses;
using Tahsilat.NET.Webhooks;
using Xunit;

namespace Tahsilat.NET.Tests
{
    public class TransactionCustomerTests
    {
        private const string WithCustomer =
            "{\"transaction_id\":75690998341504,\"amount\":49900," +
            "\"metadata\":[{\"merchant_id\":\"1234567\",\"key\":\"order_id\",\"value\":\"ORD-10045\"," +
            "\"created_at\":\"2026-11-06T06:14:37+03:00\",\"updated_at\":\"2026-11-06T06:14:37+03:00\"}]," +
            "\"customer\":{\"customer_id\":43736872748838,\"name\":\"Ayşe\",\"lastname\":\"Yılmaz\",\"email\":\"ayse@example.com\"," +
            "\"phone_code\":\"+90\",\"phone\":\"5320000000\",\"country\":\"TR\",\"city\":\"İstanbul\",\"district\":null,\"address\":null,\"zip_code\":null," +
            "\"metadata\":[{\"merchant_id\":\"1234567\",\"key\":\"cari_kodu\",\"value\":\"c-120\"," +
            "\"created_at\":\"2026-11-21T17:52:16+03:00\",\"updated_at\":\"2026-11-21T17:52:16+03:00\"}]}}";

        [Fact]
        public void Customer_FieldsAndMetadataAreRead()
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(WithCustomer)!;

            Assert.True(result.HasCustomer());
            Assert.Equal(43736872748838, result.GetCustomerId());

            var customer = result.Customer;
            Assert.Equal("Ayşe", customer.Name);
            Assert.Equal("Yılmaz", customer.LastName);
            Assert.Equal("ayse@example.com", customer.Email);
            Assert.Equal("+90", customer.PhoneCode);
            Assert.Equal("5320000000", customer.Phone);
            Assert.Equal("TR", customer.Country);
            Assert.Equal("İstanbul", customer.City);
            Assert.Null(customer.District);
            Assert.Null(customer.Address);
            Assert.Null(customer.ZipCode);

            var entry = Assert.Single(customer.Metadata);
            Assert.Equal("cari_kodu", entry.Key);
            Assert.Equal("c-120", entry.Value);
            Assert.Equal("1234567", entry.MerchantId);
            Assert.Equal("2026-11-21T17:52:16+03:00", entry.CreatedAt);
            Assert.Equal("2026-11-21T17:52:16+03:00", entry.UpdatedAt);

            Assert.Equal("c-120", result.GetCustomerMetadataValue("cari_kodu"));
            Assert.Equal(new Dictionary<string, string> { ["cari_kodu"] = "c-120" }, result.GetCustomerMetadataAsDictionary());
        }

        [Fact]
        public void TransactionMetadata_AndCustomerMetadata_AreKeptApart()
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(WithCustomer)!;

            // order_id belongs to the transaction, cari_kodu to the customer.
            Assert.Equal("ORD-10045", result.GetMetadataValue("order_id"));
            Assert.Null(result.GetMetadataValue("cari_kodu"));

            Assert.Equal("c-120", result.GetCustomerMetadataValue("cari_kodu"));
            Assert.Null(result.GetCustomerMetadataValue("order_id"));

            Assert.Equal(new[] { "order_id" }, result.GetMetadataAsDictionary().Keys);
            Assert.Equal(new[] { "cari_kodu" }, result.GetCustomerMetadataAsDictionary().Keys);
        }

        [Theory]
        [InlineData("{\"transaction_id\":1,\"customer\":null}")]
        [InlineData("{\"transaction_id\":1}")]
        public void NullOrMissingCustomer_YieldsNullsAndEmptyResultsWithoutThrowing(string json)
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(json)!;

            Assert.False(result.HasCustomer());
            Assert.Null(result.Customer);
            Assert.Null(result.GetCustomerId());
            Assert.Null(result.GetCustomerMetadataValue("cari_kodu"));
            Assert.Equal("yok", result.GetCustomerMetadataValue("cari_kodu", "yok"));
            Assert.Empty(result.GetCustomerMetadataAsDictionary());
        }

        [Fact]
        public void Customer_WithEmptyMetadata_GivesAnEmptyDictionary()
        {
            // Real sandbox shape: "metadata": []
            var result = JsonConvert.DeserializeObject<TransactionResult>(
                "{\"transaction_id\":1,\"customer\":{\"customer_id\":74990288946681,\"name\":\"Muhammet\",\"metadata\":[]}}")!;

            Assert.True(result.HasCustomer());
            Assert.Empty(result.Customer.Metadata);
            Assert.Empty(result.GetCustomerMetadataAsDictionary());
            Assert.Equal("x", result.GetCustomerMetadataValue("cari_kodu", "x"));
        }

        [Fact]
        public void GuestCustomer_MayCarryOnlyTheId()
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(
                "{\"transaction_id\":1,\"customer\":{\"customer_id\":5,\"name\":null,\"lastname\":null,\"email\":null," +
                "\"phone_code\":null,\"phone\":null,\"country\":null,\"city\":null,\"district\":null,\"address\":null,\"zip_code\":null,\"metadata\":[]}}")!;

            Assert.Equal(5, result.GetCustomerId());
            Assert.Null(result.Customer.Name);
            Assert.Null(result.Customer.Email);
        }

        [Fact]
        public async Task Retrieve_ReturnsTheCustomerBlockThroughTheClient()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, "{\"status\":true,\"message\":\"İşlem bulundu.\",\"data\":" + WithCustomer + "}");

            var result = await client.Transactions.RetrieveAsync(75690998341504);

            Assert.Equal(43736872748838, result.GetCustomerId());
            Assert.Equal("c-120", result.GetCustomerMetadataValue("cari_kodu"));
        }

        [Fact]
        public void WebhookEvent_HasNoCustomer_AndIgnoresOneIfSent()
        {
            // Webhooks deliberately carry no personal data; the model must not grow
            // a Customer property.
            Assert.Null(typeof(WebhookEvent).GetProperty("Customer"));

            var evt = JsonConvert.DeserializeObject<WebhookEvent>(WithCustomer)!;
            Assert.Equal(75690998341504, evt.TransactionId);
            Assert.Equal("ORD-10045", evt.GetMetadataValue("order_id"));
        }
    }
}
