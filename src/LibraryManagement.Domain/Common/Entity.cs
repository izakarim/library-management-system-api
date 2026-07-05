namespace LibraryManagement.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; protected set; }
}

public abstract class AuditableEntity : Entity
{
    public DateTimeOffset CreatedAt { get; protected set; }
    public DateTimeOffset? UpdatedAt { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public string? UpdatedBy { get; protected set; }

    protected AuditableEntity() { }

    protected AuditableEntity(Guid id, DateTimeOffset now, string? createdBy = null)
    {
        Id = id;
        CreatedAt = now;
        CreatedBy = createdBy;
    }

    protected void Touch(DateTimeOffset now, string? updatedBy = null)
    {
        UpdatedAt = now;
        UpdatedBy = updatedBy;
    }
}
