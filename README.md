# Enchufe ⚡

App web para recargar coches eléctricos y **pagar solo lo que consumes**.

El conductor guarda su tarjeta una vez, elige un cargador y empieza. Enchufe reserva un máximo de 30 €, cobra lo consumido al terminar y libera el resto.

> **Estado:** en desarrollo. Este documento describe el diseño previsto; la tabla de [progreso](#progreso) indica qué funciona ya.
> Los pagos usan el entorno de pruebas de Stripe y la carga es simulada: no se mueve dinero real.

## Cómo funciona el pago

1. **Guardar la tarjeta.** Los datos van del navegador a Stripe. Enchufe solo guarda un token, la marca, los 4 últimos dígitos y la caducidad.
2. **Reservar.** Al empezar la carga se autorizan 30 €, sin cobrarlos.
3. **Cobrar.** Al terminar se captura solo el importe consumido y se libera el resto.
4. **Confirmar.** Stripe avisa del resultado con un webhook firmado.

## Arquitectura

```
Navegador ── datos de tarjeta ──► Stripe
    │                              ▲  │
    ▼                              │  │ webhook firmado
Enchufe.Web ──HTTP──► Enchufe.Api ─┘◄─┘
 (Blazor)            (Minimal APIs)
                           │
                           ▼
                      PostgreSQL
```

### Capas

Enchufe sigue una **Clean Architecture simplificada**: las dependencias apuntan hacia el dominio, que no conoce ni la base de datos ni Stripe.

| Proyecto | Responsabilidad | Depende de |
|---|---|---|
| `Enchufe.Domain` | Entidades, reglas de negocio e interfaces, como `IPaymentGateway` | Nada |
| `Enchufe.Infrastructure` *(aún vacío)* | EF Core, PostgreSQL y Stripe | Domain |
| `Enchufe.Api` | Endpoints, webhooks y simulador de carga | Domain, Infrastructure |
| `Enchufe.Web` | Pantallas en Blazor; habla con la API por HTTP | Solo la API, por HTTP |

Dos proyectos de Aspire dan soporte y no contienen lógica de negocio:

- `Enchufe.AppHost` arranca y conecta todos los servicios en local.
- `Enchufe.ServiceDefaults` aporta a la API y a la web telemetría, comprobaciones de salud y reintentos.

**¿Por qué así?** Las reglas de cobro se pueden probar sin base de datos ni Stripe, y cambiar de pasarela solo afecta a Infrastructure. Se evita dividir en microservicios porque el tamaño del proyecto no lo justifica.

## Decisiones de diseño

- **Dinero en céntimos enteros**, para evitar errores de redondeo.
- **Proveedor de pago detrás de una interfaz**, para poder cambiar de pasarela sin tocar el dominio.
- **Idempotencia** en las llamadas a Stripe y en los webhooks: un reintento no cobra dos veces.
- **El webhook confirma el estado final del pago**, no la respuesta síncrona.
- **Una sola sesión activa por cargador**, garantizada en la base de datos.

## Tecnologías

.NET 10 · ASP.NET Core Minimal APIs · Blazor · MudBlazor · Entity Framework Core · PostgreSQL · Stripe · Aspire · Docker · xUnit · Testcontainers · Playwright · Azure Pipelines

## Ejecutar en local

Requisitos: .NET 10 SDK y Docker.

```bash
dotnet run --project src/Enchufe.AppHost --launch-profile https   # arranca todo
dotnet test                                                       # pruebas
```

## Progreso

- [x] Alcance y [bocetos de pantallas](docs/bocetos.md)
- [x] Esqueleto de la solución
- [ ] Estaciones y cargadores
- [ ] Guardar la tarjeta
- [ ] Reserva, carga simulada y cobro
- [ ] Webhooks
- [ ] Pruebas automáticas
- [ ] Integración continua
