using System.Net;
using Tahsilat.NET.Exceptions;
using Tahsilat.NET.Models.Enums;
using Xunit;
#if !NETFRAMEWORK
using Microsoft.Extensions.DependencyInjection;
using Tahsilat.NET.Abstractions;
using Tahsilat.NET.Extensions;
#endif

namespace Tahsilat.NET.Tests
{
    public class SubscriptionCancelTests
    {
        private const long SubscriptionId = 30655095022664;

        private const string Cancelled =
            "{\"status\":true,\"message\":\"Abonelik iptal edildi.\",\"errors\":[],\"error_code\":null," +
            "\"data\":{\"subscription_id\":30655095022664,\"status\":3,\"cancelled_at\":\"2026-11-21T16:32:56+03:00\",\"status_text\":\"cancelled\"}}";

        private const string AlreadyCancelled =
            "{\"status\":true,\"message\":\"Abonelik zaten iptal edilmiş.\",\"errors\":[],\"error_code\":null," +
            "\"data\":{\"subscription_id\":30655095022664,\"status\":3,\"cancelled_at\":\"2026-11-21T16:32:56+03:00\",\"status_text\":\"cancelled\"}}";

        [Fact]
        public async Task Cancel_PostsToTheCancelPathWithAnEmptyBody()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, Cancelled);

            await client.Subscriptions.CancelAsync(SubscriptionId);

            var request = http.Requests.Single(r => !r.IsTokenRequest);
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.EndsWith("/subscriptions/30655095022664/cancel", request.Path);
            Assert.Equal(string.Empty, request.Query);
            Assert.Equal(string.Empty, request.Body);
            // The API answers 415 to a non-GET request without a Content-Type.
            Assert.StartsWith("application/json", request.ContentType);
            Assert.Equal("tok_1", request.BearerToken);
        }

        [Fact]
        public async Task Cancel_ReadsTheCancellation()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, Cancelled);

            var result = await client.Subscriptions.CancelAsync(SubscriptionId);

            Assert.Equal(SubscriptionId, result.SubscriptionId);
            Assert.Equal((int)SubscriptionStatus.Cancelled, result.Status);
            Assert.Equal("cancelled", result.StatusText);
            Assert.Equal("2026-11-21T16:32:56+03:00", result.CancelledAt);
            Assert.True(result.IsCancelled());
        }

        [Fact]
        public async Task Cancel_AlreadyCancelled_DoesNotThrowAndKeepsTheFirstDate()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, Cancelled);
            http.Enqueue(HttpStatusCode.OK, AlreadyCancelled);

            var first = await client.Subscriptions.CancelAsync(SubscriptionId);
            var second = await client.Subscriptions.CancelAsync(SubscriptionId);

            Assert.True(second.IsCancelled());
            Assert.Equal(first.CancelledAt, second.CancelledAt);
        }

        [Fact]
        public void Cancel_SyncVariant_Works()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, Cancelled);

            var result = client.Subscriptions.Cancel(SubscriptionId);

            Assert.True(result.IsCancelled());
            Assert.EndsWith("/subscriptions/30655095022664/cancel", http.Requests.Single(r => !r.IsTokenRequest).Path);
        }

        [Fact]
        public async Task Cancel_UnknownSubscription_ThrowsValidationWithFieldError()
        {
            // Not found answers 422 (a validation error), not 404.
            var (client, http) = TestClient.WithToken();
            http.Enqueue((HttpStatusCode)422,
                "{\"status\":false,\"message\":\"Doğrulama hataları oluştu.\",\"error_code\":\"901\"," +
                "\"errors\":{\"subscription_id\":[\"Abonelik bulunamadı.\"]},\"data\":null}");

            var ex = await Assert.ThrowsAsync<TahsilatValidationException>(() => client.Subscriptions.CancelAsync(1));

            Assert.Equal("901", ex.ErrorCode);
            Assert.Equal(new[] { "Abonelik bulunamadı." }, ex.Errors["subscription_id"]);
        }

        [Fact]
        public async Task Cancel_WithPublicKeyToken_ThrowsAuthenticationAndIsNotRetried()
        {
            // 403 + 1005: the token was obtained with a public key. Unlike 1002 a
            // fresh token would not help, so there must be no refresh and no retry.
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.Forbidden,
                "{\"status\":false,\"message\":\"Bu işlem için Secret Key gereklidir.\",\"error_code\":\"1005\"}");

            var ex = await Assert.ThrowsAsync<TahsilatAuthenticationException>(() => client.Subscriptions.CancelAsync(SubscriptionId));

            Assert.Equal("1005", ex.ErrorCode);
            Assert.Equal(403, ex.StatusCode);
            Assert.Equal(2, http.Requests.Count); // token + the one cancel call
        }

        [Fact]
        public async Task Cancel_WithRejectedToken_RefreshesAndRetriesOnce()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.Forbidden, "{\"status\":false,\"message\":\"Geçersiz token\",\"error_code\":\"1002\"}");
            http.EnqueueToken("tok_2", TimeSpan.FromMinutes(10));
            http.Enqueue(HttpStatusCode.OK, Cancelled);

            var result = await client.Subscriptions.CancelAsync(SubscriptionId);

            Assert.True(result.IsCancelled());
            Assert.Equal("tok_2", http.Requests.Last().BearerToken);
        }

#if !NETFRAMEWORK
        // AddTahsilat ships in the netstandard2.0+ and net8.0+ builds only; the
        // .NET Framework builds have no Microsoft.Extensions.DependencyInjection.
        [Fact]
        public async Task Subscriptions_IsAvailableOnTheClientResolvedFromDependencyInjection()
        {
            var http = new FakeHttpMessageHandler();
            http.EnqueueToken("tok_di", TimeSpan.FromMinutes(10));
            http.Enqueue(HttpStatusCode.OK, Cancelled);

            var services = new ServiceCollection();
            services.AddTahsilat(options =>
            {
                options.ApiKey = TestClient.ApiKey;
                options.HttpMessageHandler = http;
            });

            using var provider = services.BuildServiceProvider();
            var client = provider.GetRequiredService<ITahsilatClient>();

            Assert.NotNull(client.Subscriptions);
            var result = await client.Subscriptions.CancelAsync(SubscriptionId);

            Assert.True(result.IsCancelled());
            Assert.Same(client, provider.GetRequiredService<ITahsilatClient>()); // singleton
        }
#endif
    }
}
