using Newtonsoft.Json;
using Tahsilat.NET.Extensions;
using Tahsilat.NET.Models.Responses;
using Tahsilat.NET.Webhooks;
using Xunit;

namespace Tahsilat.NET.Tests
{
    public class MetadataHelpersTests
    {
        private const string TwoEntries =
            "{\"transaction_id\":1,\"metadata\":[" +
            "{\"merchant_id\":\"1234567\",\"key\":\"order_id\",\"value\":\"ORD-10045\",\"created_at\":\"2026-11-06T06:14:37+03:00\",\"updated_at\":\"2026-11-06T06:14:38+03:00\"}," +
            "{\"key\":\"branch\",\"value\":\"İstanbul şubesi\"}]}";

        private static TransactionResult Result(string json) => JsonConvert.DeserializeObject<TransactionResult>(json)!;
        private static WebhookEvent Event(string json) => JsonConvert.DeserializeObject<WebhookEvent>(json)!;

        [Fact]
        public void GetMetadataValue_ReturnsTheValueOfAnExistingKey()
        {
            Assert.Equal("ORD-10045", Result(TwoEntries).GetMetadataValue("order_id"));
            Assert.Equal("İstanbul şubesi", Result(TwoEntries).GetMetadataValue("branch"));

            Assert.Equal("ORD-10045", Event(TwoEntries).GetMetadataValue("order_id"));
            Assert.Equal("İstanbul şubesi", Event(TwoEntries).GetMetadataValue("branch"));
        }

        [Fact]
        public void GetMetadataValue_MissingKey_ReturnsNullOrTheGivenDefault()
        {
            Assert.Null(Result(TwoEntries).GetMetadataValue("nope"));
            Assert.Equal("varsayılan", Result(TwoEntries).GetMetadataValue("nope", "varsayılan"));

            Assert.Null(Event(TwoEntries).GetMetadataValue("nope"));
            Assert.Equal("varsayılan", Event(TwoEntries).GetMetadataValue("nope", "varsayılan"));
        }

        [Fact]
        public void GetMetadataValue_IsCaseSensitive()
        {
            Assert.Null(Result(TwoEntries).GetMetadataValue("ORDER_ID"));
        }

        [Fact]
        public void GetMetadataAsDictionary_ReturnsEveryPair()
        {
            var expected = new Dictionary<string, string>
            {
                ["order_id"] = "ORD-10045",
                ["branch"] = "İstanbul şubesi"
            };

            Assert.Equal(expected, Result(TwoEntries).GetMetadataAsDictionary());
            Assert.Equal(expected, Event(TwoEntries).GetMetadataAsDictionary());
        }

        [Theory]
        [InlineData("{\"transaction_id\":1,\"metadata\":[]}")]
        [InlineData("{\"transaction_id\":1,\"metadata\":null}")]
        [InlineData("{\"transaction_id\":1}")]
        public void EmptyNullOrMissingMetadata_GivesEmptyDictionaryAndDefault(string json)
        {
            Assert.Empty(Result(json).GetMetadataAsDictionary());
            Assert.Null(Result(json).GetMetadataValue("order_id"));
            Assert.Equal("d", Result(json).GetMetadataValue("order_id", "d"));

            Assert.Empty(Event(json).GetMetadataAsDictionary());
            Assert.Equal("d", Event(json).GetMetadataValue("order_id", "d"));
        }

        [Fact]
        public void NullValue_FallsBackToTheDefault_ButTheKeyStaysInTheDictionary()
        {
            var result = Result("{\"transaction_id\":1,\"metadata\":[{\"key\":\"note\",\"value\":null}]}");

            Assert.Null(result.GetMetadataValue("note"));
            Assert.Equal("d", result.GetMetadataValue("note", "d"));
            Assert.True(result.GetMetadataAsDictionary().ContainsKey("note"));
            Assert.Null(result.GetMetadataAsDictionary()["note"]);
        }

        [Fact]
        public void RepeatedKey_LastEntryWins()
        {
            var result = Result("{\"transaction_id\":1,\"metadata\":[{\"key\":\"k\",\"value\":\"first\"},{\"key\":\"k\",\"value\":\"second\"}]}");

            Assert.Equal("second", result.GetMetadataValue("k"));
            Assert.Single(result.GetMetadataAsDictionary());
        }

        [Fact]
        public void NullKey_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Result(TwoEntries).GetMetadataValue(null!));
            Assert.Throws<ArgumentNullException>(() => Event(TwoEntries).GetMetadataValue(null!));
        }

        [Fact]
        public void MetadataEntry_ReadsMerchantIdAndTimestamps_WhichMayBeAbsent()
        {
            var metadata = Result(TwoEntries).Metadata;

            Assert.Equal("1234567", metadata[0].MerchantId);
            Assert.Equal("2026-11-06T06:14:37+03:00", metadata[0].CreatedAt);
            Assert.Equal("2026-11-06T06:14:38+03:00", metadata[0].UpdatedAt);

            Assert.Null(metadata[1].MerchantId);
            Assert.Null(metadata[1].CreatedAt);
            Assert.Null(metadata[1].UpdatedAt);
        }

        [Fact]
        public void MetadataEntry_ExtraFieldsAreAlsoReadOnProductsAndCustomers()
        {
            var product = JsonConvert.DeserializeObject<ProductResponse>(
                "{\"id\":1,\"metadata\":[{\"merchant_id\":\"179383382143\",\"key\":\"category\",\"value\":\"phone\"," +
                "\"created_at\":\"2026-11-07T00:57:00+03:00\",\"updated_at\":\"2026-11-07T00:57:00+03:00\"}]}")!;

            Assert.Equal("179383382143", product.Metadata[0].MerchantId);
            Assert.Equal("2026-11-07T00:57:00+03:00", product.Metadata[0].CreatedAt);
        }
    }
}
