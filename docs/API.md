# API Quick Reference

This document shows suggested endpoints and minimal implementation notes for the .NET Web API.

## Endpoints

- `GET /api/health`
  - Response: 200 OK

- `GET /api/tasks`
  - Response: 200 OK, JSON array of tasks

- `GET /api/tasks/{id}`
- `POST /api/tasks`
- `PUT /api/tasks/{id}`
- `DELETE /api/tasks/{id}`

## Sample controller (pseudo C# for classic .NET Web API)

```csharp
[RoutePrefix("api/tasks")]
public class TasksController : ApiController
{
    private readonly string _conn = ConfigurationManager.ConnectionStrings["BpsDb"].ConnectionString;

    [HttpGet, Route("")]
    public IHttpActionResult Get()
    {
        var list = new List<object>();
        using (var conn = new SqlConnection(_conn))
        using (var cmd = new SqlCommand("SELECT Id, Title, Description, IsComplete, CreatedAt FROM Tasks", conn))
        {
            conn.Open();
            using (var rdr = cmd.ExecuteReader())
            {
                while (rdr.Read()) list.Add(new { Id = rdr.GetInt32(0), Title = rdr.GetString(1) });
            }
        }
        return Ok(list);
    }

    [HttpPost, Route("")]
    public IHttpActionResult Post([FromBody] TaskModel model) { /* insert using ADO.NET */ }
    // PUT and DELETE similar
}
```

## Swagger

 - Add Swashbuckle via NuGet. For classic .NET Framework you can use `Swashbuckle` package; for modern .NET use `Swashbuckle.AspNetCore`.
 - Configure Swagger in `SwaggerConfig` (classic) or `Startup.cs` (Core).

Example classic registration (App_Start/SwaggerConfig.cs):

```csharp
public class SwaggerConfig
{
    public static void Register()
    {
        var thisAssembly = typeof(SwaggerConfig).Assembly;
        GlobalConfiguration.Configuration
            .EnableSwagger(c => { c.SingleApiVersion("v1", "BPS API"); })
            .EnableSwaggerUi();
    }
}
```
