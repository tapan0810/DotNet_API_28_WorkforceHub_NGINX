# WorkforceHub

WorkforceHub is an ASP.NET Core Web API project for managing employee information. The project has been extended with **NGINX** to demonstrate reverse proxying, distributing requests across multiple API instances, and configuring response caching.

## Project overview

The solution brings together:

- **ASP.NET Core Web API** for the backend HTTP endpoints.
- **Entity Framework Core** for database access and schema migrations.
- **SQL Server** as the relational database used by the application.
- **NGINX** as a reverse proxy in front of the API.
- **Multiple API instances** to demonstrate upstream load balancing.
- **NGINX proxy caching** configured for eligible successful responses.

## Architecture

```text
                         Client
                           |
                           | HTTP :8081
                           v
                    +--------------+
                    |    NGINX     |
                    | Reverse Proxy|
                    | Cache Config |
                    +--------------+
                           |
                    Upstream group
                    (round robin)
                     /     |     \
                    /      |      \
                   v       v       v
             +---------+ +---------+ +---------+
             | API     | | API     | | API     |
             | :5000   | | :5001   | | :5002   |
             +---------+ +---------+ +---------+
                    \      |      /
                     \     |     /
                      v    v    v
                   +------------+
                   |  Database  |
                   | SQL Server |
                   +------------+
```

NGINX listens on port **8081** and proxies requests to the API upstream group. The three local API instances are configured on ports **5000**, **5001**, and **5002**. NGINX uses its default round-robin upstream selection unless another balancing method is configured.

## Technology stack

| Area | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API (.NET 10) |
| ORM / data access | Entity Framework Core |
| Database | Microsoft SQL Server |
| Reverse proxy | NGINX 1.30.9 |
| Load balancing | NGINX upstream (round robin by default) |
| Caching | NGINX `proxy_cache` |

## API

The employee controller is routed through:

```text
/api/employee
```

When NGINX is running, the endpoint is available locally at:

```text
http://localhost:8081/api/employee
```

The same endpoint can be tested directly against each API instance:

```text
http://127.0.0.1:5000/api/employee
http://127.0.0.1:5001/api/employee
http://127.0.0.1:5002/api/employee
```

## NGINX configuration

The NGINX configuration is stored in:

```text
nginx/nginx.conf
```

The configuration includes:

1. An upstream group named `workforcehub_backend` containing the three API instances.
2. A server listening on port `8081` that forwards requests to that upstream group.
3. Forwarded request headers such as `Host`, `X-Real-IP`, `X-Forwarded-For`, and `X-Forwarded-Proto`.
4. A proxy cache zone named `workforcehub_cache` with a configured cache directory, size limit, and inactivity period.
5. A cache validity rule for HTTP `200` responses with a 30-second validity period.
6. Diagnostic response headers intended to expose cache status and the selected upstream address.

> **Current verification note:** The NGINX configuration has passed `nginx.exe -t`, and the proxied employee endpoint has returned HTTP 200. The custom diagnostic headers have not yet appeared in the observed responses, so cache `MISS`/`HIT` behaviour and upstream distribution still need to be verified. Configuration being present does not, by itself, prove that caching is active.

## Running locally

### 1. Start the API instances

From the API project directory, run each instance in a separate terminal. For example:

```powershell
dotnet run --urls "http://127.0.0.1:5000"
dotnet run --urls "http://127.0.0.1:5001"
dotnet run --urls "http://127.0.0.1:5002"
```

If the project is already running on one of these ports, do not start a duplicate process on that port.

### 2. Install and configure NGINX

Download and extract NGINX for your operating system. Update the paths in `nginx/nginx.conf` as needed for your machine, especially the `proxy_cache_path` directory.

Copy the repository configuration into the extracted NGINX installation's `conf` directory, or start NGINX with this configuration file explicitly.

### 3. Validate and start/reload NGINX

From the NGINX installation directory on Windows:

```cmd
nginx.exe -t
nginx.exe
```

After changing the configuration:

```cmd
nginx.exe -t
nginx.exe -s reload
```

### 4. Test the proxied API

```cmd
curl.exe -i http://localhost:8081/api/employee
```

A successful response should return HTTP `200 OK` and the employee API JSON payload.

## Important caching and security considerations

- The current cache configuration is intended as a local learning/demo setup.
- Do **not** put authenticated or user-specific employee responses into a shared cache without carefully defining cache keys, access controls, and bypass rules.
- For production, avoid caching responses containing sensitive or personal employee information. Consider disabling caching for private API routes and bypassing/no-caching requests with authorization or session cookies.
- Do not commit NGINX cache contents, logs, PID files, or NGINX executable binaries to this repository.
- Use a portable cache directory rather than a machine-specific absolute path in the committed configuration.
- Do not commit credentials, connection strings containing secrets, or environment-specific sensitive configuration.

## Repository structure

The repository is expected to contain the API project and the NGINX configuration, for example:

```text
WorkforceHub/
├── EmployeeManagement.Api/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   └── Program.cs
├── nginx/
│   └── nginx.conf
├── EmployeeManagement.sln
└── README.md
```

The exact folders may differ depending on the current solution layout.

## Learning outcomes

This project demonstrates how to:

- Build and expose REST endpoints with ASP.NET Core Web API.
- Connect an API to SQL Server using Entity Framework Core and migrations.
- Run multiple instances of the same API on different local ports.
- Place NGINX in front of an API as a reverse proxy.
- Configure an NGINX upstream group for load balancing.
- Configure an NGINX proxy cache and understand the need to verify cache eligibility and cache status.

---

**WorkforceHub** — ASP.NET Core Web API with NGINX reverse proxy, load-balancing configuration, and proxy-caching configuration.
