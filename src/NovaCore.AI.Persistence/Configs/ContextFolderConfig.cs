using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextFolderConfig : IEntityTypeConfiguration<ContextFolder>
{
    public void Configure(EntityTypeBuilder<ContextFolder> builder)
    {
        builder.ToTable("context_folders");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(ContextNames.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Path)
            .HasMaxLength(4000)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder
            .HasIndex(x => new { x.ParentId, x.Name })
            .HasFilter("status <> 'Deleted'")
            .AreNullsDistinct(false)
            .IsUnique();

        builder.HasIndex(x => x.Path);

        builder.ConfigureCommonFields();
    }
}
