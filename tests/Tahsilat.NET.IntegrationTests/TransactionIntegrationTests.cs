using Tahsilat.NET.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tahsilat.NET.IntegrationTests
{
    public class TransactionIntegrationTests : TestBase
    {
        /// <summary>
        /// Needs any existing sandbox transaction in Tahsilat:TransactionId.
        /// Without it the test returns.
        /// </summary>
        [Fact]
        public async Task RetrieveTransaction_ShouldReturnValidData()
        {
            if (KnownTransactionId == 0)
                return;

            var result = await Client.Transactions.RetrieveAsync(KnownTransactionId);

            Assert.NotNull(result);
            Assert.Equal(KnownTransactionId, result.TransactionId);
            Assert.True(result.Amount > 0);

            // charged_amount: komisyon müşteriye yansımadıysa null gelebilir
            if (result.ChargedAmount.HasValue)
            {
                Assert.True(result.ChargedAmount.Value >= 0);
                Assert.False(string.IsNullOrEmpty(result.FormattedChargedAmount));
            }

            // helper: charged_amount varsa onu, yoksa amount'u döner
            var decimal_ = result.GetChargedAmountDecimal();
            Assert.True(decimal_ > 0);

            // Abonelik ödemesiyse subscription bloğu dolu gelir (sandbox'ta doğrulandı:
            // ilk 3D ödemede cycle_number=0, is_initial_payment=true, status=active).
            if (result.HasSubscription())
            {
                Assert.True(result.GetSubscriptionId() > 0);
                Assert.True(result.GetSubscriptionCycleNumber() >= 0);
                Assert.False(string.IsNullOrEmpty(result.Subscription.StatusText));
                Assert.False(string.IsNullOrEmpty(result.Subscription.NextBillingAt));
                Assert.NotEqual("Bilinmiyor", result.GetSubscriptionStatusTextTr());
            }
            else
            {
                Assert.Null(result.GetSubscriptionId());
            }

            // customer bloğu: müşterisi olan işlemde dolu, yoksa null. Müşterinin
            // metadata'sı hiç yoksa boş liste gelir (null değil).
            if (result.HasCustomer())
            {
                Assert.True(result.GetCustomerId() > 0);
                Assert.NotNull(result.Customer.Metadata);
                Assert.Equal(result.Customer.Metadata.Count, result.GetCustomerMetadataAsDictionary().Count);
            }
            else
            {
                Assert.Null(result.GetCustomerId());
                Assert.Empty(result.GetCustomerMetadataAsDictionary());
            }

            // İşlemin kendi metadata'sı yardımcılarla okunabiliyor
            var metadata = result.GetMetadataAsDictionary();
            Assert.NotNull(metadata);
            foreach (var pair in metadata)
                Assert.Equal(pair.Value, result.GetMetadataValue(pair.Key));
            Assert.Equal("yok", result.GetMetadataValue("bu_anahtar_yok", "yok"));
        }

        [Fact]
        public async Task RetrieveUnknownTransaction_ShouldThrowNotFound()
        {
            // Var olmayan 14 haneli bir ID: API 404 döner, SDK NotFound'a çevirir.
            await Assert.ThrowsAsync<Tahsilat.NET.Exceptions.TahsilatNotFoundException>(
                () => Client.Transactions.RetrieveAsync(10000000000001));
        }
    }
}
