using NovaCore.AI.Domain.Composition;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextConfigurationConfig : IEntityTypeConfiguration<ContextConfiguration>
{
    public void Configure(EntityTypeBuilder<ContextConfiguration> builder)
    {
        builder.ToTable("context_configurations");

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
            .HasMaxLength(1000);

        builder
            .OwnsMany(
                x => x.Selectors,
                owned =>
                {
                    owned.ToJson("selectors");
                    owned.Property(x => x.Kind).HasConversion<string>();
                });

        builder
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
