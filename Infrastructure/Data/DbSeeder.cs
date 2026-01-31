using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (!context.States.Any())
        {
            context.States.AddRange(
                new State { Name = "Pendiente", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new State { Name = "En Progreso", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new State { Name = "Completado", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            );

            context.SaveChanges();
        }
    }
}
