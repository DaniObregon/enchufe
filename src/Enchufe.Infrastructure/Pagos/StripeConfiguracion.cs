using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Stripe;

namespace Enchufe.Infrastructure.Pagos;

public static class StripeConfiguracion
{
    /// <summary>Registra el cliente de Stripe con la clave secreta guardada en la configuración.</summary>
    public static IServiceCollection AddStripe(this IServiceCollection services) =>
        services.AddSingleton<IStripeClient>(proveedor =>
        {
            var clave = proveedor.GetRequiredService<IConfiguration>()["Stripe:SecretKey"];

            if (string.IsNullOrWhiteSpace(clave))
            {
                throw new InvalidOperationException(
                    "Falta Stripe:SecretKey. Guárdala con: dotnet user-secrets set \"Stripe:SecretKey\" \"sk_test_...\" --project src/Enchufe.Api");
            }

            return new StripeClient(clave);
        });
}
