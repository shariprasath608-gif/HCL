# Day 2 – Practical task

Create an ASP.NET Core Web API.
Implement GET, POST, PUT and DELETE.
Create a service layer.
Test every endpoint using Swagger and Postman.

## Run in VS Code

1. Install the .NET 8 SDK and the C# Dev Kit extension.
2. Open the EmployeeApi folder in VS Code.
3. In its integrated terminal, run:

   ```powershell
   dotnet restore
   dotnet run --launch-profile http
   ```

   Alternatively, use F5 to build and debug.

4. Open http://localhost:5080/swagger/index.html in your browser.

## Swagger test steps

Use Try it out, then Execute. Start with POST, and copy the returned employeeId for GET, PUT and DELETE.

| Method | Route | Expected status |
|---|---|---|
| GET | /api/employees | 200 OK |
| POST | /api/employees | 201 Created |
| GET | /api/employees/{id} | 200 OK |
| PUT | /api/employees/{id} | 200 OK |
| DELETE | /api/employees/{id} | 204 No Content |
| GET | /api/employees/{id} (after deletion) | 404 Not Found |
| POST | /api/employees (invalid body) | 400 Bad Request |

POST body:

```json
{
  "employeeName": "Meena",
  "salary": 45000,
  "departmentId": 1,
  "joiningDate": "2024-06-01"
}
```

For PUT, use the same fields with a different salary (e.g. 52000).

## Postman

Import EmployeeApi.postman_collection.json into Postman. Keep the API running.
Use the Collection Runner to run the entire collection in order. It stores the
created employee ID automatically and includes assertions for status codes and
response bodies. The final requests verify deletion and input validation.

The API uses an in-memory employee service, independent of the SQL exercise.
Data resets when the API restarts. A database connection is not required.
The Postman and Swagger tests are prepared for local execution, not recorded
as passed in advance.
