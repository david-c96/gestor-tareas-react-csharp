namespace TaskManagement.Domain.Entities;

public class State
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Relación 1 a muchos
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
