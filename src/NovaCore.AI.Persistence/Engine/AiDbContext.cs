using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.AI.Persistence.Engine;

public sealed class AiDbContext(DbContextOptions<AiDbContext> options)
    : DbContextBase(options)
{
}
