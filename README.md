# HealthSync API

HealthSync is a .NET microservices API for managing patients, doctors, and appointments. The repository implements three HTTP services backed by separate PostgreSQL databases, using EF Core for persistence and MassTransit with RabbitMQ for integration messaging.

## Overview

The system is divided into three service contexts:

- **Patients**: registration, profile updates, activation/deactivation, and uniqueness checks.
- **Doctors**: doctor management, search, specialty lookup, activation/deactivation, and availability windows.
- **Appointments**: scheduling, updates, cancellation, completion, filtering, and availability checks.

The services use ASP.NET Core minimal APIs. Application use cases are feature-specific handlers, with FluentValidation for request validation and repository abstractions for EF Core persistence.

## Architecture

```mermaid
flowchart LR
    Client[HTTP Client] --> Kong[Kong API Gateway]
    Kong --> Patients[Patients API]
    Kong --> Doctors[Doctors API]
    Kong --> Appointments[Appointments API]
    Patients --> PatientDB[(healthsync_patients)]
    Doctors --> DoctorDB[(healthsync_doctors)]
    Appointments --> AppointmentDB[(healthsync_appointments)]
    Patients --> Rabbit[RabbitMQ]
    Doctors --> Rabbit
    Appointments --> Rabbit
```

Each service follows an API/Application/Domain/Infrastructure structure:

```text
API             HTTP endpoints, Swagger setup, host composition
Application     Feature handlers, requests/commands/queries, contracts,
                validators, repository interfaces
Domain          Aggregates and entities, domain exceptions, business rules
Infrastructure  EF Core DbContexts, repositories, Unit of Work,
                MassTransit configuration, consumers
```

### Implemented Patterns

- **Microservices**: separate Patients, Doctors, and Appointments contexts.
- **Database-per-service**: dedicated PostgreSQL databases.
- **Event-driven messaging**: MassTransit publishes integration records to RabbitMQ.
- **Vertical feature organization**: use cases are grouped into `Create`, `Update`, `Cancel`, `Availability`, and similar folders.
- **CQRS-style separation**: command/query request types and handlers are separated, without MediatR or another request bus.
- **Domain-Driven Design concepts**: aggregate roots, entities, read models, and domain exceptions.
- **EF Core Outbox/Inbox**: all three DbContexts register MassTransit inbox/outbox entities and migrations.
- **Read models**: Doctors stores patient data locally; Appointments stores patient and doctor data locally.
- **Eventual consistency**: appointment validation depends on asynchronously replicated read models.
- **Unit of Work**: the shared abstraction wraps EF Core save and optional transaction operations.

## Services

### Patients

| Item           | Implementation                                                                    |
| -------------- | --------------------------------------------------------------------------------- |
| Responsibility | Patient registration, profile updates, activation/deactivation, uniqueness checks |
| API            | `src/Services/Patients/HealthSync.Patients.Api`                                   |
| Application    | `src/Services/Patients/HealthSync.Patients.Application`                           |
| Domain         | `src/Services/Patients/HealthSync.Patients.Domain`                                |
| Infrastructure | `src/Services/Patients/HealthSync.Patients.Infrastructure`                        |
| DbContext      | `PatientDbContext`                                                                |
| Database       | `healthsync_patients`                                                             |
| Main entity    | `Patient`                                                                         |

### Doctors

| Item           | Implementation                                           |
| -------------- | -------------------------------------------------------- |
| Responsibility | Doctor management and availability windows               |
| API            | `src/Services/Doctors/HealthSync.Doctors.Api`            |
| Application    | `src/Services/Doctors/HealthSync.Doctors.Application`    |
| Domain         | `src/Services/Doctors/HealthSync.Doctors.Domain`         |
| Infrastructure | `src/Services/Doctors/HealthSync.Doctors.Infrastructure` |
| DbContext      | `DoctorDbContext`                                        |
| Database       | `healthsync_doctors`                                     |
| Main entities  | `Doctor`, `DoctorAvailability`, `PatientReadModel`       |

### Appointments

| Item           | Implementation                                                     |
| -------------- | ------------------------------------------------------------------ |
| Responsibility | Scheduling and appointment lifecycle                               |
| API            | `src/Services/Appointments/HealthSync.Appointments.Api`            |
| Application    | `src/Services/Appointments/HealthSync.Appointments.Application`    |
| Domain         | `src/Services/Appointments/HealthSync.Appointments.Domain`         |
| Infrastructure | `src/Services/Appointments/HealthSync.Appointments.Infrastructure` |
| DbContext      | `AppointmentDbContext`                                             |
| Database       | `healthsync_appointments`                                          |
| Main entities  | `Appointment`, `PatientReadModel`, `DoctorReadModel`               |

## Technology Stack

| Technology               | Version                           | Purpose                                         |
| ------------------------ | --------------------------------- | ----------------------------------------------- |
| C#                       | Latest language syntax configured | Main programming language                       |
| .NET                     | 10.0                              | Runtime and application framework               |
| SDK                      | 10.0.114                          | Pinned in `global.json`                         |
| ASP.NET Core             | `net10.0`                         | HTTP APIs and minimal endpoints                 |
| Entity Framework Core    | 10.0.15                           | ORM and migrations                              |
| Npgsql EF provider       | 10.0.0                            | PostgreSQL provider                             |
| PostgreSQL               | 16-alpine                         | Service databases                               |
| MassTransit              | 8.5.12                            | Messaging abstraction and middleware            |
| MassTransit EF Core      | 8.5.12                            | Inbox, outbox, and receive-endpoint persistence |
| RabbitMQ                 | 4-management                      | AMQP message broker                             |
| FluentValidation         | 12.0.0 / 12.1.1                   | Request validation                              |
| Swashbuckle.AspNetCore   | 11.0.1                            | Swagger generation                              |
| OpenTelemetry hosting    | 1.15.3                            | MassTransit tracing and metrics registration    |
| Kong                     | `latest`                          | DB-less API gateway configuration               |
| Prometheus node exporter | `prom/node-exporter`              | Host metrics container                          |
| Docker Compose           | Not specified                     | Local infrastructure                            |
| Dev Containers           | .NET 10 Noble image               | Reproducible development environment            |
| GitHub Actions           | setup-dotnet v4.3.1               | Build CI workflow                               |
| Lefthook                 | 2.1.6                             | Commit lint and secret scanning hooks           |
| Commitlint               | 21.0.1                            | Conventional Commit validation                  |

## API Routes

### Patients

Base route: `/api/v1/patients`

- `POST /`
- `GET /`
- `GET /{id}`
- `PUT /{id}`
- `POST /{id}/activate`
- `POST /{id}/deactivate`
- `DELETE /{id}`

### Doctors

Base route: `/api/v1/doctors`

- `POST /`
- `GET /`
- `GET /search?query=...`
- `GET /specialty/{specialty}`
- `GET /{id}`
- `PUT /{id}`
- `POST /{id}/activate`
- `POST /{id}/deactivate`
- `DELETE /{id}`
- `POST /{id}/availability`
- `PUT /{id}/availability/{availabilityId}`
- `GET /{id}/availability`

### Appointments

Base route: `/api/v1/appointments`

- `POST /`
- `GET /` with optional `patientId`, `doctorId`, `status`, `from`, and `to` query parameters
- `POST /availability`
- `GET /{id}`
- `PUT /{id}`
- `POST /{id}/cancel`
- `POST /{id}/complete`
- `DELETE /{id}`

## Messaging

### MassTransit Configuration

The shared `AddHealthSyncMassTransit` extension configures:

- Kebab-case endpoint names.
- Consumer assemblies discovered from each infrastructure assembly.
- RabbitMQ host, port, virtual host, username, and password from configuration.
- Automatic RabbitMQ startup.
- MassTransit endpoint instrumentation.
- Automatic receive-endpoint discovery.

### Message Flow

```mermaid
sequenceDiagram
    participant C as API Handler
    participant A as Domain/Repository
    participant DB as Service DbContext
    participant O as EF Outbox
    participant R as RabbitMQ
    participant I as Receive Endpoint
    participant V as Consumer

    C->>A: Validate and mutate entity
    C->>O: Publish IPublishEndpoint message
    C->>DB: Save entity and outbox atomically
    O->>R: MassTransit outbox dispatcher
    R->>I: Deliver to configured endpoint
    I->>V: Entity Framework inbox middleware
    V->>DB: Update read model or consume state
```

Publish calls occur before `SaveChangesAsync` in application handlers. The EF outbox middleware is responsible for persisting and dispatching messages with service database operations.

### Retry and Redelivery

All three infrastructure registrations configure receive endpoints with:

- Five immediate message retries.
- Delayed redelivery intervals of 5, 15, and 30 minutes.
- EF Outbox middleware on receive endpoints.
- Bus outbox with a delivery limit of 100 and a delivery timeout of 45 seconds.
- PostgreSQL as the EF Outbox provider.

### Infrastructure

From the repository root:

```bash
docker compose -f deployments/docker-compose/docker-compose.yml up -d
```

| Service             | Host port      | Container port |
| ------------------- | -------------- | -------------- |
| PostgreSQL          | 5432           | 5432           |
| RabbitMQ AMQP       | 5672           | 5672           |
| RabbitMQ management | 15672          | 15672          |
| Kong proxy          | 8000           | 8000           |
| Kong HTTPS proxy    | 8443           | 8443           |
| Kong admin API      | localhost:8001 | 8001           |
| node_exporter       | 9101           | 9100           |

### Infrastructure Credentials

PostgreSQL and RabbitMQ default to:

- Username: `healthsync`
- Password: `healthsync`

Database names:

- `healthsync_patients`
- `healthsync_doctors`
- `healthsync_appointments`

RabbitMQ virtual host: `/`

RabbitMQ management: `http://localhost:15672`

### Run the APIs

Use separate terminals:

```bash
dotnet run --project src/Services/Patients/HealthSync.Patients.Api
dotnet run --project src/Services/Doctors/HealthSync.Doctors.Api
dotnet run --project src/Services/Appointments/HealthSync.Appointments.Api
```

Launch-profile ports:

| API          | URL                     |
| ------------ | ----------------------- |
| Patients     | `http://localhost:5099` |
| Doctors      | `http://localhost:5098` |
| Appointments | `http://localhost:5100` |

Swagger URLs in Development:

- `http://localhost:5099/swagger`
- `http://localhost:5098/swagger`
- `http://localhost:5100/swagger`

## Database Setup

Create or start the infrastructure, then apply migrations with the EF Core CLI:

```bash
dotnet ef database update \
  --project src/Services/Patients/HealthSync.Patients.Infrastructure \
  --startup-project src/Services/Patients/HealthSync.Patients.Api

dotnet ef database update \
  --project src/Services/Doctors/HealthSync.Doctors.Infrastructure \
  --startup-project src/Services/Doctors/HealthSync.Doctors.Api

dotnet ef database update \
  --project src/Services/Appointments/HealthSync.Appointments.Infrastructure \
  --startup-project src/Services/Appointments/HealthSync.Appointments.Api
```

## License

Licensed under the MIT License. See [LICENSE](LICENSE).
