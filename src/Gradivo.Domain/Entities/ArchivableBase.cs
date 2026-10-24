namespace Gradivo.Domain.Entities;

public abstract class ArchivableBase : Base
{
    public DateTimeOffset? ArchivedAtUtc { get; set; }
}
