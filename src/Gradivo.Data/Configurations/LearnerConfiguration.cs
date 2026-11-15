using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class LearnerConfiguration : IEntityTypeConfiguration<Learner>
{
    public void Configure(EntityTypeBuilder<Learner> builder)
    {
        builder.ToTable("learner"); builder.HasKey(x => x.Id).HasName("pk_learner"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(150).IsRequired(); builder.Property(x => x.IdentityUserId).HasColumnName("identity_user_id"); builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.Property(x => x.ArchivedAtUtc).HasColumnName("archived_at_utc");
        builder.HasIndex(x => x.IdentityUserId).IsUnique().HasDatabaseName("uq_learner_identity_user");
    }
}
