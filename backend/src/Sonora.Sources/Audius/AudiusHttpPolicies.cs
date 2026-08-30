using Polly;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;

namespace Sonora.Sources.Audius;

internal static class AudiusHttpPolicies
{
    internal static readonly AsyncCircuitBreakerPolicy<HttpResponseMessage> CircuitBreaker =
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .AdvancedCircuitBreakerAsync(
                failureThreshold: 1.0,
                samplingDuration: TimeSpan.FromSeconds(30),
                minimumThroughput: 5,
                durationOfBreak: TimeSpan.FromSeconds(60));

    private static readonly IAsyncPolicy<HttpResponseMessage> Retry =
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                3,
                attempt => TimeSpan.FromMilliseconds(Math.Pow(2, attempt) * 200)
                           + TimeSpan.FromMilliseconds(Random.Shared.Next(0, 100)));

    private static readonly IAsyncPolicy<HttpResponseMessage> Combined =
        Policy.WrapAsync(CircuitBreaker, Retry);

    public static IAsyncPolicy<HttpResponseMessage> RetryAndCircuitBreaker() => Combined;
}
