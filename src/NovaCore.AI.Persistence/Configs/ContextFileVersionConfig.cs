using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextFileVersionConfig : IEntityTypeConfiguration<ContextFileVersion>
{
    public void Configure(EntityTypeBuilder<ContextFileVersion> builder)
    {
        builder.ToTable("context_file_versions");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.StorageKey)
            .HasMaxLength(500)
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
            .Property(x => x.IdempotencyKey)
            .HasMaxLength(200);

        builder
            .HasIndex(x => new { x.FileId, x.VersionNo })
            .IsUnique();

        builder
            .HasIndex(x => x.IdempotencyKey)
            .HasFilter("idempotency_key IS NOT NULL")
            .IsUnique();

        builder.HasIndex(x => new { x.Status, x.ExpiresAt });

        builder.ConfigureCommonFields();
    }
}
