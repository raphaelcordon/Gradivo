using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.Identity;

public sealed class GradivoIdentityDbContext(DbContextOptions<GradivoIdentityDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("identity");

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("AspNetUsers", "identity");
            entity.Property(user => user.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<IdentityRole<Guid>>(entity =>
        {
            entity.ToTable("AspNetRoles", "identity");
            entity.Property(role => role.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("AspNetUserRoles", "identity");
        modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("AspNetUserClaims", "identity");
        modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("AspNetUserLogins", "identity");
        modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("AspNetRoleClaims", "identity");
        modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("AspNetUserTokens", "identity");
    }
}
