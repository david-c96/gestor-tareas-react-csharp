using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/states")]
public class StatesController : ControllerBase
{
    private readonly AppDbContext _context;

    public StatesController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/states
    [HttpPost]
    public async Task<IActionResult> Create(State state)
    {
        _context.States.Add(state);
        await _context.SaveChangesAsync();
        return Ok(state);
    }

    // GET: api/states
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.States.ToListAsync());
    }
}

