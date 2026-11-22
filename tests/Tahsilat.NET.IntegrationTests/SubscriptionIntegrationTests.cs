using System.Threading.Tasks;
using Tahsilat.NET.Exceptions;
using Tahsilat.NET.Models.Enums;
using Xunit;

namespace Tahsilat.NET.IntegrationTests
{
    public class SubscriptionIntegrationTests : TestBase
    {
        /// <summary>
        /// Changes nothing: a subscription that does not exist answers 422 with the
        /// reason under errors.subscription_id. Proves the route, the empty POST
        /// body and the error mapping against the real API.
        /// </summary>
        [Fact]
        public async Task CancelUnknownSubscription_ShouldThrowValidationWithFieldError()
        {
            var ex = await Assert.ThrowsAsync<TahsilatValidationException>(
                () => Client.Subscriptions.CancelAsync(10000000000001));

            Assert.Equal("901", ex.ErrorCode);
            Assert.True(ex.Errors.ContainsKey("subscription_id"));
        }

        /// <summary>
        /// IRREVERSIBLE on first run: cancels the subscription whose ID is in
        /// Tahsilat:CancellableSubscriptionId. Without it the test returns.
        /// Cancelling is idempotent, so later runs keep passing against the same
        /// subscription and must report the date of the first cancellation.
        /// </summary>
        [Fact]
        public async Task CancelSubscription_ShouldCancelAndBeIdempotent()
        {
            if (CancellableSubscriptionId == 0)
                return;

            var first = await Client.Subscriptions.CancelAsync(CancellableSubscriptionId);

            Assert.Equal(CancellableSubscriptionId, first.SubscriptionId);
            Assert.Equal((int)SubscriptionStatus.Cancelled, first.Status);
            Assert.Equal("cancelled", first.StatusText);
            Assert.False(string.IsNullOrEmpty(first.CancelledAt));
            Assert.True(first.IsCancelled());

            var second = await Client.Subscriptions.CancelAsync(CancellableSubscriptionId);

            Assert.True(second.IsCancelled());
            Assert.Equal(first.CancelledAt, second.CancelledAt);
        }
    }
}
