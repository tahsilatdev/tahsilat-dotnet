using System.Threading;
using System.Threading.Tasks;
using Tahsilat.NET.Models.Responses;

namespace Tahsilat.NET.Services.Interfaces
{
    /// <summary>
    /// Operations on existing subscriptions. A subscription is not created here:
    /// it comes into being when a payment that contains a recurring product is
    /// completed (see <see cref="IPaymentService"/>).
    /// </summary>
    public interface ISubscriptionService
    {
        /// <summary>
        /// Cancels a subscription. Takes effect immediately and cannot be undone;
        /// earlier payments are not refunded and no further charges are made.
        /// A subscription still waiting for its first payment can be cancelled too.
        ///
        /// The call is idempotent: cancelling an already cancelled subscription
        /// succeeds and returns the date of the first cancellation, so it is safe
        /// to call again after a timeout.
        /// </summary>
        /// <param name="subscriptionId">
        /// The 14-digit ID from <c>Subscription.SubscriptionId</c> of a transaction
        /// result or webhook event.
        /// </param>
        /// <exception cref="Exceptions.TahsilatValidationException">
        /// 422: the subscription does not exist, belongs to another merchant or the
        /// ID is malformed. Details are in <c>Errors["subscription_id"]</c>.
        /// </exception>
        Task<SubscriptionCancellation> CancelAsync(long subscriptionId, CancellationToken ct = default);

        /// <inheritdoc cref="CancelAsync"/>
        SubscriptionCancellation Cancel(long subscriptionId);
    }
}
