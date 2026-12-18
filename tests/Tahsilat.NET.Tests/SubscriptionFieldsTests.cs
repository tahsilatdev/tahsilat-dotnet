using System.Net;
using Newtonsoft.Json;
using Tahsilat.NET.Extensions;
using Tahsilat.NET.Models.Enums;
using Tahsilat.NET.Models.Responses;
using Tahsilat.NET.Webhooks;
using Xunit;

namespace Tahsilat.NET.Tests
{
    public class SubscriptionFieldsTests
    {
        private const string RecurringCycle =
            "{\"transaction_id\":75690998341504,\"amount\":49900,\"formatted_amount\":\"499.00\"," +
            "\"payment_status\":1,\"transaction_status\":2," +
            "\"subscription\":{\"subscription_id\":19464539815644,\"status\":1,\"cycle_number\":1," +
            "\"next_billing_at\":\"2027-01-05T09:00:03+03:00\",\"cancelled_at\":null,\"status_text\":\"active\",\"is_initial_payment\":false}}";

        [Fact]
        public void TransactionResult_ReadsSubscriptionBlock()
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(RecurringCycle)!;

            Assert.True(result.HasSubscription());
            Assert.Equal(19464539815644, result.GetSubscriptionId());
            Assert.Equal(1, result.GetSubscriptionCycleNumber());
            Assert.False(result.IsInitialSubscriptionPayment());
            Assert.Equal("Aktif", result.GetSubscriptionStatusTextTr());
            Assert.Equal("active", result.Subscription.StatusText);
            Assert.Equal((int)SubscriptionStatus.Active, result.Subscription.Status);
            Assert.Equal("2027-01-05T09:00:03+03:00", result.Subscription.NextBillingAt);
            Assert.Null(result.Subscription.CancelledAt);
            Assert.True(result.IsSuccess());
        }

        [Fact]
        public void WebhookEvent_ReadsSubscriptionBlockAndFormattedAmount()
        {
            var evt = JsonConvert.DeserializeObject<WebhookEvent>(RecurringCycle)!;

            Assert.True(evt.HasSubscription());
            Assert.Equal(19464539815644, evt.GetSubscriptionId());
            Assert.Equal(1, evt.GetSubscriptionCycleNumber());
            Assert.Equal("Aktif", evt.GetSubscriptionStatusTextTr());
            Assert.Equal("499.00", evt.FormattedAmount);
        }

        [Fact]
        public void InitialPayment_IsCycleZero()
        {
            var evt = JsonConvert.DeserializeObject<WebhookEvent>(
                "{\"transaction_id\":1,\"subscription\":{\"subscription_id\":7,\"status\":2,\"cycle_number\":0,\"is_initial_payment\":true}}")!;

            Assert.True(evt.IsInitialSubscriptionPayment());
            Assert.Equal(0, evt.GetSubscriptionCycleNumber());
            Assert.Equal("Ödeme Bekliyor", evt.GetSubscriptionStatusTextTr());
        }

        [Theory]
        [InlineData("{\"transaction_id\":1,\"subscription\":null}")]
        [InlineData("{\"transaction_id\":1}")]
        public void NullOrMissingSubscription_MeansNotASubscriptionPayment(string json)
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(json)!;
            var evt = JsonConvert.DeserializeObject<WebhookEvent>(json)!;

            Assert.False(result.HasSubscription());
            Assert.Null(result.Subscription);
            Assert.Null(result.GetSubscriptionId());
            Assert.Null(result.GetSubscriptionCycleNumber());
            Assert.False(result.IsInitialSubscriptionPayment());
            Assert.Null(result.GetSubscriptionStatusTextTr());

            Assert.False(evt.HasSubscription());
            Assert.Null(evt.GetSubscriptionStatusTextTr());
        }

        [Theory]
        [InlineData(1, "Aktif")]
        [InlineData(2, "Ödeme Bekliyor")]
        [InlineData(3, "İptal Edildi")]
        [InlineData(4, "Tamamlandı")]
        [InlineData(5, "İlk Ödeme Bekleniyor")]
        [InlineData(99, "Bilinmiyor")]
        public void SubscriptionStatus_TurkishLabels(int status, string expected)
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(
                "{\"transaction_id\":1,\"subscription\":{\"subscription_id\":7,\"status\":" + status + "}}")!;

            Assert.Equal(expected, result.GetSubscriptionStatusTextTr());
        }

        [Fact]
        public void ProductResponse_ReadsRecurringFieldsAndPaymentLink()
        {
            var product = JsonConvert.DeserializeObject<ProductResponse>(
                "{\"id\":55195540441484,\"product_name\":\"Premium Üyelik\",\"price\":49900," +
                "\"is_recurring\":true,\"billing_interval\":3,\"interval_count\":1,\"recurring_text\":\"Aylık\"," +
                "\"payment_link\":{\"has_payment_link\":true,\"url\":\"https://pay.tahsilat.com/x\"}}")!;

            Assert.True(product.IsRecurring);
            Assert.Equal((int)BillingInterval.Month, product.BillingInterval);
            Assert.Equal(1, product.IntervalCount);
            Assert.Equal("Aylık", product.RecurringText);
            Assert.True(product.PaymentLink.HasPaymentLink);
            Assert.Equal("https://pay.tahsilat.com/x", product.PaymentLink.Extra["url"]!.ToString());
        }

        [Fact]
        public void ProductGet_ReadsEditLockAndSubscriptionLink()
        {
            // Real sandbox shape of GET products/{id} for a product used by an active subscription.
            var product = JsonConvert.DeserializeObject<ProductResponse>(
                "{\"id\":50853257515222,\"product_name\":\"SAMSUNG\",\"price\":7895000,\"is_recurring\":true," +
                "\"edit_lock\":{\"locked\":true,\"reason\":\"Bu ürün aktif bir abonelikte kullanıldığından adı ve tutarı değiştirilemez.\"}," +
                "\"subscription\":{\"has_subscription\":true}}")!;

            Assert.True(product.EditLock.Locked);
            Assert.Contains("aktif bir abonelikte", product.EditLock.Reason);
            Assert.True(product.Subscription.HasSubscription);

            var free = JsonConvert.DeserializeObject<ProductResponse>(
                "{\"id\":1,\"edit_lock\":{\"locked\":false,\"reason\":null},\"subscription\":{\"has_subscription\":false}}")!;
            Assert.False(free.EditLock.Locked);
            Assert.Null(free.EditLock.Reason);
            Assert.False(free.Subscription.HasSubscription);

            // Search rows and create responses carry neither block.
            var row = JsonConvert.DeserializeObject<ProductResponse>("{\"id\":1,\"product_name\":\"x\"}")!;
            Assert.Null(row.EditLock);
            Assert.Null(row.Subscription);
        }

        [Fact]
        public async Task CustomerGet_ReadsNotesAndSubscriptionLink()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK,
                "{\"status\":true,\"data\":{\"id\":80797856192885,\"name\":\"Berk\"," +
                "\"notes\":[{\"id\":7,\"merchant_id\":1234567,\"customer_id\":80797856192885,\"note\":\"VIP\",\"created_by\":3,\"updated_by\":3," +
                "\"created_at\":\"2026-12-18T10:00:00+03:00\",\"updated_at\":\"2026-12-18T10:00:00+03:00\"," +
                "\"formatted_created_at\":\"18 Aralık 2026\",\"created_by_name\":\"Ayşe Yılmaz\"}]," +
                "\"subscription\":{\"has_subscription\":false}}}");

            var customer = await client.Customers.GetAsync(80797856192885);

            var note = Assert.Single(customer.Notes);
            Assert.Equal(7, note.Id);
            Assert.Equal("VIP", note.Note);
            Assert.Equal("Ayşe Yılmaz", note.CreatedByName);
            Assert.False(customer.Subscription.HasSubscription);
        }

        [Theory]
        [InlineData("\"notes\":[]", 0)]
        [InlineData("\"notes\":[{\"note\":\"a\"},{\"note\":\"b\",\"created_by\":null}]", 2)]
        public void CustomerGet_ReadsAnyNumberOfNotes(string notes, int expected)
        {
            var customer = JsonConvert.DeserializeObject<CustomerResponse>("{\"id\":1," + notes + "}")!;

            Assert.Equal(expected, customer.Notes.Count);
        }

        [Fact]
        public void Customer_WithoutNotes_HasNullNotes()
        {
            var customer = JsonConvert.DeserializeObject<CustomerResponse>("{\"id\":1}")!;

            Assert.Null(customer.Notes);
        }

        [Fact]
        public void PaymentLink_WithoutLink_IsJustTheFlag()
        {
            // Real sandbox shape: {"payment_link":{"has_payment_link":false}}
            var product = JsonConvert.DeserializeObject<ProductResponse>(
                "{\"id\":1,\"product_name\":\"x\",\"price\":1,\"payment_link\":{\"has_payment_link\":false}}")!;

            Assert.False(product.PaymentLink.HasPaymentLink);
            Assert.Null(product.PaymentLink.Extra);
        }

        [Fact]
        public void OneOffProduct_HasNullRecurringFields()
        {
            var product = JsonConvert.DeserializeObject<ProductResponse>("{\"id\":1,\"product_name\":\"Tek seferlik\",\"price\":1000}")!;

            Assert.False(product.IsRecurring);
            Assert.Null(product.BillingInterval);
            Assert.Null(product.IntervalCount);
            Assert.Null(product.RecurringText);
        }
    }
}
