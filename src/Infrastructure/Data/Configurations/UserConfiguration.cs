using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Table names are explicit: entities are registered by IAggregateRootEntity, not by DbSet properties.
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Username).HasMaxLength(300);
        builder.Property(u => u.Password).HasMaxLength(300);
        builder.Property(u => u.Email).HasMaxLength(300);
        builder.Property(u => u.PhoneNumber).HasMaxLength(300);
        
        builder.HasIndex(u => u.PhoneNumber).IsUnique();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.Username).IsUnique();

        builder.HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(u => u.Tokens)
                .WithOne(u=> u.User)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);
    }
}