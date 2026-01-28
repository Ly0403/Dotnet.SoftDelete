using Dotnet.SoftDelete.Domain.Abstracts;

namespace Dotnet.SoftDelete.Domain.Entities;

public sealed class Customer : Entity, ISoftDeletable
{
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
}
