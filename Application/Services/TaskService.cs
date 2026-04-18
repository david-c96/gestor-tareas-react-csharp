using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IStateRepository _stateRepository;

    public TaskService(
        ITaskRepository taskRepository,
        IStateRepository stateRepository)
    {
        _taskRepository = taskRepository;
        _stateRepository = stateRepository;
    }

    public Task<IEnumerable<TaskItem>> GetTasksAsync()
        => _taskRepository.GetAllAsync();

    public Task<TaskItem?> GetTaskByIdAsync(int id)
        => _taskRepository.GetByIdAsync(id);

    public async Task CreateAsync(TaskItem task)
    {
        var state = await _stateRepository.GetByIdAsync(task.StateId);

        if (state == null)
            throw new Exception("Estado no válido");

        await _taskRepository.AddAsync(task);
    }

    public async Task UpdateAsync(TaskItem task)
    {
        var state = await _stateRepository.GetByIdAsync(task.StateId);

        if (state == null)
            throw new Exception("Estado no válido");

        await _taskRepository.UpdateAsync(task);
    }

    public Task DeleteAsync(TaskItem task)
        => _taskRepository.DeleteAsync(task);
}
