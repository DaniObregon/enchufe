# Bocetos de pantallas (fase 0)

Las cuatro pantallas son del **conductor**. El panel de administración es opcional (fase 8).

Recorrido: **Estaciones → elegir cargador → Carga en vivo → Recibo / Historial**. Sin tarjeta guardada, "Empezar carga" lleva antes a **Mi tarjeta**.

## 1. Estaciones y cargadores

```
┌──────────────────────────────────────┐
│ Enchufe        Estaciones  Historial │
├──────────────────────────────────────┤
│ Castelldefels Playa       2/3 libres │
│ Passeig Marítim, 100               ▾ │
│  ┌────────────────────────────────┐  │
│  │ C1 ·  22 kW · 0,45 €/kWh       │  │
│  │ ● Libre        [Empezar carga] │  │
│  ├────────────────────────────────┤  │
│  │ C2 ·  50 kW · 0,59 €/kWh       │  │
│  │ ○ Cargando                     │  │
│  └────────────────────────────────┘  │
│ Barcelona Sants           1/2 libres │
│ Carrer de Sants, 50                ▸ │
└──────────────────────────────────────┘
```

- Al pulsar "Empezar carga" se avisa antes: "Reservaremos 30 € en Visa •••• 4242. Solo pagarás lo que consumas".
- Solo se puede pulsar en cargadores libres.
- Mejora posterior: las mismas estaciones como puntos en un mapa. Al tocar un punto se abre su lista de cargadores.

## 2. Mi tarjeta

```
┌──────────────────────────────────────┐
│ Mi tarjeta                           │
│ Visa •••• 4242   12/30               │
├──────────────────────────────────────┤
│ Añadir otra                          │
│ ┌──────────────────────────────────┐ │
│ │ Formulario de Stripe Elements    │ │
│ │ (iframe de Stripe)               │ │
│ └──────────────────────────────────┘ │
│ Tu tarjeta va directa a Stripe.      │
│                    [Guardar tarjeta] │
└──────────────────────────────────────┘
```

- Estados: sin tarjeta, guardando, reto 3D Secure, guardada, rechazada.

## 3. Carga en vivo

```
┌──────────────────────────────────────┐
│ Castelldefels Playa · C1 · 22 kW     │
│                                      │
│               12,40 €                │
│        27,56 kWh  ·  01:15:09        │
│                                      │
│ ████████████░░░░░░░░░░░░░░░░░        │
│ 12,40 € de 30 € reservados           │
│                                      │
│          [ Terminar carga ]          │
└──────────────────────────────────────┘
```

- Al llegar a 30 € la carga se corta sola.
- Estados: autorizando, cargando, cobrando, cobrada, fallida.
- El simulador puede acelerar el tiempo para no esperar una hora en cada prueba.

## 4. Historial y recibo

```
┌──────────────────────────────────────┐
│ Mis cargas                           │
├──────────────────────────────────────┤
│ 28/12  Castelldefels Playa · C1      │
│        27,56 kWh   12,40 €   Cobrada │
│ 27/12  Barcelona Sants · C2          │
│        —            0,00 €   Fallida │
├──────────────────────────────────────┤
│ Recibo del 28/12                     │
│ 27,56 kWh × 0,45 €/kWh      12,40 €  │
│ Reservado                   30,00 €  │
│ Liberado                    17,60 €  │
│ Visa •••• 4242                       │
└──────────────────────────────────────┘
```
