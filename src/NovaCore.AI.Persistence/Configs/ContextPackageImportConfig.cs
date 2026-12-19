using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextPackageImportConfig : IEntityTypeConfiguration<ContextPackageImport>
{
    public void Configure(EntityTypeBuilder<ContextPackageImport> builder)
    {
        builder.ToTable("context_package_imports");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Version)
            .HasMaxLength(20)
            .IsRequired();

        builder
            .Property(x => x.PackageName)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .HasIndex(x => new { x.PackageId, x.Version })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
