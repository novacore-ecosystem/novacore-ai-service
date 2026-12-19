using NovaCore.AI.Domain.Composition;

namespace NovaCore.AI.Persistence.Configs;

public sealed class ContextAssignmentConfig : IEntityTypeConfiguration<ContextAssignment>
{
    public void Configure(EntityTypeBuilder<ContextAssignment> builder)
    {
        builder.ToTable("context_assignments");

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
            .HasOne<ContextConfiguration>()
            .WithMany()
            .HasForeignKey(x => x.ConfigurationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.Application, x.Feature })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
