# Finanzas personales · .NET 8 + Angular

![CI](https://github.com/ManuelLegua/finanzas-personales/actions/workflows/ci.yml/badge.svg)

Aplicación web para administrar el sueldo en soles: registra ingresos y gastos (únicos o mensuales), los agrupa por categoría y calcula cuánto puedes ahorrar cada mes.

*Personal finance web app (.NET 8 Web API + Angular + MongoDB) built with Clean Architecture.*

<!-- Agrega aquí una captura: docs/captura-panel.png -->
<!-- ![Panel](docs/captura-panel.png) -->

## Qué hace

- Registra **ingresos y gastos** con categoría, fecha y descripción.
- Marca un movimiento como **recurrente** (alquiler, internet, sueldo) y se cuenta cada mes desde su fecha de inicio.
- Muestra el **resumen del mes**: total de ingresos, total de gastos, gastos recurrentes, ahorro posible y porcentaje de ahorro.
- Desglosa los **gastos por categoría** con su porcentaje.

## Tecnologías

| Capa | Tecnología |
|---|---|
| Backend | C# · .NET 8 · ASP.NET Core Web API · MediatR (CQRS) · FluentValidation |
| Datos | MongoDB (MongoDB.Driver) |
| Frontend | Angular 20 · componentes standalone · signals · Reactive Forms |
| Pruebas | xUnit · FluentAssertions · Jasmine/Karma |
| CI | GitHub Actions |

## Arquitectura

Clean Architecture (hexagonal): el dominio no depende de nada y la base de datos se conecta por un puerto.

```
src/
├── Finanzas.Domain          → Entidad Movimiento y reglas de negocio
├── Finanzas.Application     → Casos de uso (comandos y consultas con MediatR), validaciones
├── Finanzas.Infrastructure  → Repositorio MongoDB (implementa IMovimientoRepository)
└── Finanzas.Api             → Controladores REST, manejo de errores, Swagger
tests/
└── Finanzas.Application.Tests
frontend/                    → Angular
```

```
Api ──► Application ──► Domain
 │            ▲
 └──► Infrastructure
```

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/movimientos?anio=2026&mes=12` | Movimientos del mes (incluye recurrentes) |
| POST | `/api/movimientos` | Registra un ingreso o gasto |
| DELETE | `/api/movimientos/{id}` | Elimina un movimiento |
| GET | `/api/resumen/{anio}/{mes}` | Resumen del mes |

Ejemplo de cuerpo para `POST /api/movimientos`:

```json
{
  "tipo": "Gasto",
  "monto": 850.00,
  "categoria": "Vivienda",
  "descripcion": "Alquiler",
  "fecha": "2026-12-05",
  "esRecurrente": true
}
```

Los errores de validación responden `400` con `ProblemDetails`.

## Cómo correrlo

Requisitos: .NET 8 SDK, Node 22, Docker (o un MongoDB local).

```bash
# 1. Base de datos
docker compose up -d

# 2. API  → http://localhost:5080/swagger
dotnet run --project src/Finanzas.Api --launch-profile http

# 3. Frontend → http://localhost:4200
cd frontend
npm install
npm start
```

## Pruebas

```bash
dotnet test
cd frontend && npx ng test --watch=false
```

## Próximos pasos

- [ ] Metas de ahorro por mes
- [ ] Autenticación con JWT
- [ ] Gráfico de evolución de los últimos 6 meses
- [ ] Despliegue (Azure App Service + MongoDB Atlas)

## Autor

**Manuel Legua Mendoza** · Desarrollador Full Stack .NET / Angular · [LinkedIn](https://www.linkedin.com/in/manuelleguamendoza)

Licencia MIT.
