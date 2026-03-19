using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VanguardFSM.Shared.Models;
using VanguardFSM.UserService.Data;

namespace VanguardFSM.UserService.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly UserDbContext _db;

    public UsersController(UserDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
        => Ok(await _db.Users.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<User>> GetById(int id)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet("workers/available")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<User>>> GetAvailableWorkers()
        => Ok(await _db.Users.AsNoTracking().Where(u => u.Role == "Worker" && u.IsAvailable).ToListAsync());
}

