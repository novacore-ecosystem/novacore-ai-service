using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextAuditEntryConfig : IEntityTypeConfiguration<ContextAuditEntry>
{
    public void Configure(EntityTypeBuilder<ContextAuditEntry> builder)
    {
        builder.ToTable("context_audit_entries");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Action)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.ResourceType)
            .HasMaxLength(50)
            .IsRequired();

        builder
            .Property(x => x.Detail)
            .HasMaxLength(500);

        builder.HasIndex(x => new { x.ResourceType, x.ResourceId });
        builder.HasIndex(x => x.CreatedAt);

        builder.ConfigureCommonFields();
    }
}
