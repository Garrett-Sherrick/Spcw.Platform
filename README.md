# SPCW: Secure Postgres Connect Writer

SPCW (Secure Postgres Connect Writer) is an enterprise-grade, high-throughput audit log ingestion microservice engineered natively for pure C# using **.NET 10**. 

The architecture is designed under a strict **Zero-Trust infrastructure posture**, completely decoupling runtime operations from static configuration files. It serves as a reference implementation for containerized, highly resilient data ingestion pipelines within modern Internal Developer Platforms (IDPs).

---

## ── Architectural Overview & Data Lineage ──

SPCW functions as a decoupled platform buffer designed to consume telemetry payloads or security events from platform actors, validate structural invariants, and execute type-safe persistence operations directly to a hardened PostgreSQL storage layer.

### System Topology
* **Runtime Layer:** Isolated .NET 10 minimal API host utilizing native Serilog patterns for structured trace auditing.
* **Persistence Layer:** PostgreSQL 16 (Alpine-optimized variant) executing optimized execution paths via specialized database indexing strategy (jsonb, uuid).
* **Security Model:** Runtime-only host environment injection. Zero static configuration footprint (appsettings.json is fundamentally forbidden).

---

## ── High-Security & Platform Posture ──

1. **Zero Configuration Drift:** The application contains zero local configuration files. All operational metrics—including database connection strings—are dynamically interpolated at runtime directly through the host environment profile.
2. **Principle of Least Privilege:** The application API container does not possess administrative or structural mutations capabilities over the database layout. Schema lifecycles are explicitly isolated from runtime application deployment pipelines.
3. **Hardened Containerization:** The compilation relies on multi-stage, non-root execution profiles targeting minimal, distroless runtime environments to fundamentally eliminate the host container exploit surface area.
4. **Automated Guardrails:** The repository implements an integrated CI/CD execution pipeline utilizing remote GitHub Action runners to enforce automated linting, type safety compliance, and static container CVE vulnerability assessment via Trivy scanners before staging artifacts.

---

## ── Local Development Onboarding ──

To boot up the complete containerized stack locally along with its required environment invariants, execute the following commands in your terminal from the solution directory:

* Task 1: Generate your untracked, local environment runtime state file by copying the template:
  cp .env.example .env

* Task 2: Execute the compose engine runner to build the fresh .NET binaries from source, map the infrastructure variables, and bring up the container network topology:
  docker compose up --build -d

* Task 3: Ensure the container ecosystem has initialized cleanly and the healthcheck indicators report a stable cluster state:
  docker compose ps

---

## ── Repository Structure ──

* **.github/workflows/build-pipeline.yml** - Node 24 compliant CI/CD validation engine
* **deployments/datastore/init.sql** - Pure SQL structural database schema invariants
* **deployments/docker-compose.yml** - Local multi-container configuration with resource boundaries
* **Spcw.Platform.Api/Program.cs** - Host bootstrapper, validation loops, and endpoint layer
* **Spcw.Platform.Api/Spcw.Platform.Api.csproj** - Clean .NET 10 framework project file
* **Spcw.Platform.Api/Dockerfile** - Hardened multi-stage non-root build definition
* **.env.example** - Safe runtime configuration onboarding template
* **.gitignore** - Hardened platform engineering source-control filter
* **Spcw.Platform.sln** - Top-level solution wrapper