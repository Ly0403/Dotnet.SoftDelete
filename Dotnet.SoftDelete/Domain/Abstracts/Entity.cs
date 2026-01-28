namespace Dotnet.SoftDelete.Domain.Abstracts;

public abstract class Entity
{
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; init; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
}