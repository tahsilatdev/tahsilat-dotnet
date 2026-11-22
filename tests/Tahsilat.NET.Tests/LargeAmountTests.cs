using System.Net;
using Newtonsoft.Json;
using Tahsilat.NET.Models.Common;
using Tahsilat.NET.Models.Requests;
using Tahsilat.NET.Models.Responses;
using Tahsilat.NET.Webhooks;
using Xunit;

namespace Tahsilat.NET.Tests
{
    /// <summary>
    /// Amounts are in kuruş and the API allows up to 100,000,000,000 (1 billion TL).
    /// An int tops out at 2,147,483,647 (21,474,836.47 TL), so every amount field
    /// must be a long.
    /// </summary>
    public class LargeAmountTests
    {
        private const long ApiMaximum = 100_000_000_000;      // 1,000,000,000.00 TL
        private const long JustAboveInt = 2_147_483_648;      // int.MaxValue + 1

        [Theory]
        [InlineData(JustAboveInt)]
        [InlineData(ApiMaximum)]
        public void TransactionResult_ReadsAmountsBeyondInt(long amount)
        {
            var result = JsonConvert.DeserializeObject<TransactionResult>(
                "{\"transaction_id\":1,\"amount\":" + amount + ",\"charged_amount\":" + amount + "}")!;

            Assert.Equal(amount, result.Amount);
            Assert.Equal(amount, result.ChargedAmount);
            Assert.Equal(amount / 100m, result.GetChargedAmountDecimal());
        }

        [Fact]
        public void WebhookEvent_ReadsAmountsBeyondInt()
        {
            var evt = JsonConvert.DeserializeObject<WebhookEvent>("{\"transaction_id\":1,\"amount\":" + ApiMaximum + "}")!;

            Assert.Equal(ApiMaximum, evt.Amount);
        }

        [Fact]
        public void ProductResponse_ReadsPricesBeyondInt()
        {
            var product = JsonConvert.DeserializeObject<ProductResponse>("{\"id\":1,\"price\":" + ApiMaximum + "}")!;

            Assert.Equal(ApiMaximum, product.Price);
        }

        [Fact]
        public void RefundResponse_ReadsFourteenDigitIdsAndLargeAmounts()
        {
            var refund = JsonConvert.DeserializeObject<RefundResponse>(
                "{\"id\":1,\"payment_transaction_id\":96285089833148,\"merchant_id\":179383382143," +
                "\"refund_amount\":" + ApiMaximum + ",\"refund_charged_amount\":" + ApiMaximum + "}")!;

            Assert.Equal(96285089833148, refund.PaymentTransactionId);
            Assert.Equal(179383382143, refund.MerchantId);
            Assert.Equal(ApiMaximum, refund.RefundAmount);
            Assert.Equal(ApiMaximum, refund.RefundChargedAmount);
        }

        [Fact]
        public async Task Requests_SendAmountsBeyondIntAsPlainDigits()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, "{\"status\":true,\"data\":{\"transaction_id\":1,\"payment_page_url\":\"https://p\"}}");
            http.Enqueue(HttpStatusCode.OK, "{\"status\":true,\"data\":{\"id\":1}}");
            http.Enqueue(HttpStatusCode.OK, "{\"status\":true,\"message\":\"ok\",\"data\":null}");
            http.Enqueue(HttpStatusCode.OK, "{\"status\":true,\"data\":{\"meta\":{},\"products\":[]}}");

            await client.Payments.CreateAsync(new PaymentCreateRequest
            {
                Amount = ApiMaximum,
                Currency = "TRY",
                Products = new List<ProductItem> { new ProductItem { ProductName = "Yat", Price = ApiMaximum } }
            });
            await client.Products.CreateAsync(new ProductCreateRequest { ProductName = "Yat", Price = ApiMaximum });
            await client.Transactions.RefundAsync(new RefundCreateRequest { TransactionId = 1, Amount = JustAboveInt, Description = "x" });
            await client.Products.SearchAsync(new ProductSearchRequest { Financial = new PriceFilter { Price = ApiMaximum, Operator = ">=" } });

            var calls = http.Requests.Where(r => !r.IsTokenRequest).ToList();
            Assert.Equal("100000000000", calls[0].Form["amount"]);
            Assert.Contains("\"price\":100000000000", calls[0].Form["products"]);
            Assert.Equal("100000000000", calls[1].Form["price"]);
            Assert.Equal("2147483648", calls[2].Form["amount"]);
            Assert.Equal("100000000000", calls[3].QueryPairs["financial[price]"]);
        }
    }
}
