using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextFileConfig : IEntityTypeConfiguration<ContextFile>
{
    public void Configure(EntityTypeBuilder<ContextFile> builder)
    {
        builder.ToTable("context_files");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(ContextNames.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.ContentType)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder
            .Property(x => x.Category)
            .HasMaxLength(100);

        builder
            .Property(x => x.Tags)
            .HasColumnType("text[]");

        builder
            .Property(x => x.SourcePackage)
            .HasMaxLength(200);

        builder
            .HasIndex(x => new { x.FolderId, x.Name })
            .HasFilter("status <> 'Deleted'")
            .AreNullsDistinct(false)
            .IsUnique();

        builder
            .HasIndex(x => x.Tags)
            .HasMethod("gin");

        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => new { x.Status, x.DeletedAt });

        builder.ConfigureCommonFields();
    }
}
