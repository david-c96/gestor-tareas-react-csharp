using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public Task<IEnumerable<TaskItem>> GetTasksAsync()
        => _taskRepository.GetAllAsync();

    public Task<TaskItem?> GetTaskByIdAsync(int id)
        => _taskRepository.GetByIdAsync(id);

    public Task CreateAsync(TaskItem task)
        => _taskRepository.AddAsync(task);

    public Task UpdateAsync(TaskItem task)
        => _taskRepository.UpdateAsync(task);

    public Task DeleteAsync(TaskItem task)
        => _taskRepository.DeleteAsync(task);
}
