namespace DDD_Ecomerce.Shared;

public readonly record struct AuditInfo
{
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}