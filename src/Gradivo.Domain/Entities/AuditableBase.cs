namespace Gradivo.Domain.Entities;

public abstract class AuditableBase : ArchivableBase
{
    public Guid? CreatedByUserId { get; set; }

    public Guid? UpdatedByUserId { get; set; }
}
