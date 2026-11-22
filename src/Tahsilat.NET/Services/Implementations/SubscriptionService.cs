using System.Threading;
using System.Threading.Tasks;
using Tahsilat.NET.Infrastructure.Http;
using Tahsilat.NET.Models.Common;
using Tahsilat.NET.Models.Responses;
using Tahsilat.NET.Services.Interfaces;

namespace Tahsilat.NET.Services.Implementations
{
    internal class SubscriptionService : BaseService, ISubscriptionService
    {
        public SubscriptionService(ITahsilatHttpClient http) : base(http) { }

        public async Task<SubscriptionCancellation> CancelAsync(long subscriptionId, CancellationToken ct = default)
        {
            var req = CreatePost($"subscriptions/{subscriptionId}/cancel");
            var response = await _http.SendAndReadAsync<ApiResponse<SubscriptionCancellation>>(req, ct).ConfigureAwait(false);
            return response?.Data;
        }

        public SubscriptionCancellation Cancel(long subscriptionId)
        {
            var req = CreatePost($"subscriptions/{subscriptionId}/cancel");
            var response = _http.SendAndRead<ApiResponse<SubscriptionCancellation>>(req);
            return response?.Data;
        }
    }
}
