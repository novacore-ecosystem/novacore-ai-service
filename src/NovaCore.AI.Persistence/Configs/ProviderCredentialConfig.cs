namespace NovaCore.AI.Persistence.Configs;

public sealed class ProviderCredentialConfig : IEntityTypeConfiguration<ProviderCredential>
{
    public void Configure(EntityTypeBuilder<ProviderCredential> builder)
    {
        builder.ToTable("provider_credentials");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Provider)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.EncryptedSecret)
            .HasMaxLength(4000)
            .IsRequired();

        builder
            .Property(x => x.Hint)
            .HasMaxLength(16);

        builder
            .Property(x => x.BaseUrl)
            .HasMaxLength(500);

        builder
            .HasIndex(x => x.Provider)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
