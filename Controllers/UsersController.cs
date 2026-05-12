using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ConstructAPI.Models;

namespace ConstructAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IConfiguration config) : ControllerBase
{
    private SqlConnection CreateConnection() =>
        new(config.GetConnectionString("ConstructDB"));

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        using var conn = CreateConnection();
        var users = await conn.QueryAsync<User>("dbo.usp_Users_GetAll",
            commandType: System.Data.CommandType.StoredProcedure);
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        using var conn = CreateConnection();
        var user = await conn.QueryFirstOrDefaultAsync<User>("dbo.usp_Users_GetById",
            new { UserId = id },
            commandType: System.Data.CommandType.StoredProcedure);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
    {
        using var conn = CreateConnection();
        var result = await conn.QueryFirstAsync<dynamic>("dbo.usp_Users_Insert",
            new { req.FullName, req.Email, req.PasswordHash, req.Role },
            commandType: System.Data.CommandType.StoredProcedure);
        return Ok(new { UserId = (int)result.UserId });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest req)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_Users_Update",
            new { UserId = id, req.FullName, req.Role, req.IsActive },
            commandType: System.Data.CommandType.StoredProcedure);
        return NoContent();
    }

    public record CreateUserRequest(string FullName, string Email, string PasswordHash, string Role = "Requestor");
    public record UpdateUserRequest(string FullName, string Role, bool IsActive);
}
