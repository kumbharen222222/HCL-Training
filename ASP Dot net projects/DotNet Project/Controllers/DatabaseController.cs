using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Data;

namespace OrderManagement.Controllers;

[ApiController]
[Route("api/database")]
public sealed class DatabaseController(
    AppDBContext dbContext) : ControllerBase
{
    [HttpGet("health")]
    public async Task<IActionResult> Health(CancellationToken cancellationToken)
    {
        if (!await dbContext.Database.CanConnectAsync(cancellationToken))
        {
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "SQLite connection failed.",
                detail: "Check that the configured database file path is writable.");
        }

        var connection = dbContext.Database.GetDbConnection();
        return Ok(new
        {
            status = "connected",
            database = connection.DataSource,
            provider = dbContext.Database.ProviderName
        });
    }
}
