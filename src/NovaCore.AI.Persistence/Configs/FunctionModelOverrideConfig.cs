namespace NovaCore.AI.Persistence.Configs;

public sealed class FunctionModelOverrideConfig : IEntityTypeConfiguration<FunctionModelOverride>
{
    public void Configure(EntityTypeBuilder<FunctionModelOverride> builder)
    {
        builder.ToTable("function_model_overrides");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Application)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Feature)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Provider)
            .HasMaxLength(100);

        builder
            .Property(x => x.Model)
            .HasMaxLength(200);

        builder
            .Property(x => x.CredentialSource)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder
            .Property(x => x.Tier)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder
            .HasIndex(x => new { x.Application, x.Feature })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
