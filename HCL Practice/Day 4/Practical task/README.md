# Day 4 – Security, Testing & Web Foundations
.NET 10 SDK required. Open this folder in VS Code. The project is self-contained except for NuGet restore.

## Run the registration API and landing page
```bash
dotnet restore Marketplace.Api
dotnet run --project Marketplace.Api --urls http://localhost:5084
```
Open http://localhost:5084. The responsive HTML/CSS/Bootstrap page submits JSON using Fetch and async/await.

## Run unit and integration tests
```bash
dotnet test Marketplace.Tests --collect:"XPlat Code Coverage"
```
The tests use xUnit, Moq and WebApplicationFactory. Tests cover successful and invalid registration, duplicate email, password hashing and the landing page. Coverage output is in Marketplace.Tests/TestResults.

## API
POST /api/registrations
```json
{"name":"Hari","email":"hari@example.test","password":"StrongPass123!"}
```
Expected: 201 Created (valid), 400 Bad Request (invalid input), 409 Conflict (duplicate email).

Serilog writes structured registration events and HTTP request timing/status to the console and rolling logs in the working directory. No password or full email is logged. The repository is in memory to keep this training task easy to run; records reset when the process stops. This is a learning sample, not a production identity system. A production app also needs persistent storage, HTTPS, rate limits, email verification and authentication, among other protections. The page and API share an origin, so no cross-origin policy is required here.
