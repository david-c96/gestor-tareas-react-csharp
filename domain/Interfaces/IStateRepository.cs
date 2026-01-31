using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces;

public interface IStateRepository
{
    Task<IEnumerable<State>> GetAllAsync();
    Task<State?> GetByIdAsync(int id);
    Task<State?> GetByNameAsync(string name);
    Task AddAsync(State state);
    Task DeleteAsync(State state);
}
