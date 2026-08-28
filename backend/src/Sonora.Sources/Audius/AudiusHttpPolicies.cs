using Polly;
using Polly.Extensions.Http;

namespace Sonora.Sources.Audius;

internal static class AudiusHttpPolicies
{
    public static IAsyncPolicy<HttpResponseMessage> RetryAndCircuitBreaker()
    {
        var retry = HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                3,
                attempt => TimeSpan.FromMilliseconds(Math.Pow(2, attempt) * 200)
                           + TimeSpan.FromMilliseconds(Random.Shared.Next(0, 100)));

        var circuitBreaker = HttpPolicyExtensions
            .HandleTransientHttpError()
            .AdvancedCircuitBreakerAsync(
                failureThreshold: 1.0,
                samplingDuration: TimeSpan.FromSeconds(30),
                minimumThroughput: 5,
                durationOfBreak: TimeSpan.FromSeconds(60));

        return Policy.WrapAsync(circuitBreaker, retry);
    }
}
