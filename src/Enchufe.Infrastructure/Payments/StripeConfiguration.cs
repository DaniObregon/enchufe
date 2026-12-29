using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Stripe;

namespace Enchufe.Infrastructure.Payments;

public static class StripeConfiguration
{
    /// <summary>Registers the Stripe client with the secret key from configuration.</summary>
    public static IServiceCollection AddStripe(this IServiceCollection services) =>
        services.AddSingleton<IStripeClient>(provider =>
        {
            var key = provider.GetRequiredService<IConfiguration>()["Stripe:SecretKey"];

            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException(
                    "Stripe:SecretKey is missing. Set it with: dotnet user-secrets set \"Stripe:SecretKey\" \"sk_test_...\" --project src/Enchufe.Api");
            }

            return new StripeClient(key);
        });
}
