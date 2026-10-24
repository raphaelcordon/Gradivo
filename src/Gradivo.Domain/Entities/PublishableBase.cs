namespace Gradivo.Domain.Entities;

public abstract class PublishableBase : AuditableBase
{
    public bool IsPublished { get; set; } = true;
}
