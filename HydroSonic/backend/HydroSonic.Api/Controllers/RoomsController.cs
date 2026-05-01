using System.Data;
using Dapper;
using HydroSonic.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace HydroSonic.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly IDbConnection _dbConnection;

    public RoomsController(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    [HttpGet]
    public IActionResult GetRooms()
    {
        var rooms = _dbConnection.Query<Room>(
            "SELECT * FROM Rooms ORDER BY Id ASC").ToList();

        return Ok(new {
            success = true,
            data = rooms,
            message = "ok"
        });
    }
}