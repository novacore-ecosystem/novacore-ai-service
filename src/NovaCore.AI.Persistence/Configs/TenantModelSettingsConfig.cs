namespace NovaCore.AI.Persistence.Configs;

public sealed class TenantModelSettingsConfig : IEntityTypeConfiguration<TenantModelSettings>
{
    public void Configure(EntityTypeBuilder<TenantModelSettings> builder)
    {
        builder.ToTable("tenant_model_settings");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.DefaultProvider)
            .HasMaxLength(100);

        builder
            .Property(x => x.DefaultModel)
            .HasMaxLength(200);

        builder
            .Property(x => x.DefaultCredentialSource)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder
            .Property(x => x.DefaultTier)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.ConfigureCommonFields();
    }
}
