using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextPackageDraftConfig : IEntityTypeConfiguration<ContextPackageDraft>
{
    public void Configure(EntityTypeBuilder<ContextPackageDraft> builder)
    {
        builder.ToTable("context_package_drafts");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(2000);

        builder
            .Property(x => x.Category)
            .HasMaxLength(100);

        builder
            .Property(x => x.Tags)
            .HasColumnType("text[]");

        builder
            .Property(x => x.CoverUrl)
            .HasMaxLength(500);

        builder
            .Property(x => x.PublisherName)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.FileIds)
            .HasColumnType("uuid[]");

        builder
            .Property(x => x.LastVersion)
            .HasMaxLength(20);

        builder
            .HasIndex(x => x.PackageId)
            .HasFilter("package_id IS NOT NULL")
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
