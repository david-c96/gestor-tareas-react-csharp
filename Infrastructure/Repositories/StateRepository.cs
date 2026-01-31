using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class StateRepository : IStateRepository
{
    private readonly AppDbContext _context;

    public StateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<State>> GetAllAsync()
        => await _context.States.AsNoTracking().ToListAsync();

    public async Task<State?> GetByIdAsync(int id)
        => await _context.States.FindAsync(id);

    public async Task<State?> GetByNameAsync(string name)
        => await _context.States.FirstOrDefaultAsync(s => s.Name == name);

    public async Task AddAsync(State state)
    {
        await _context.States.AddAsync(state);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(State state)
    {
        _context.States.Remove(state);
        await _context.SaveChangesAsync();
    }
}
