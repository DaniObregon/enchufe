using Enchufe.Infrastructure.Payments;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Stripe;

namespace Enchufe.UnitTests;

public class StripeConfigurationTests
{
    [Fact]
    public void Creates_the_client_with_the_configured_secret_key()
    {
        var client = CreateServices("sk_test_example").GetRequiredService<IStripeClient>();

        Assert.Equal("sk_test_example", client.ApiKey);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Explains_how_to_fix_a_missing_secret_key(string? key)
    {
        var services = CreateServices(key);

        var error = Assert.Throws<InvalidOperationException>(() => services.GetRequiredService<IStripeClient>());

        Assert.Contains("dotnet user-secrets set", error.Message);
    }

    private static ServiceProvider CreateServices(string? key)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Stripe:SecretKey"] = key })
            .Build();

        return new ServiceCollection().AddSingleton<IConfiguration>(configuration).AddStripe().BuildServiceProvider();
    }
}
