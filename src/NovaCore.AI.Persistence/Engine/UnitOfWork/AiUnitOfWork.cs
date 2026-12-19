using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.AI.Persistence.Engine.UnitOfWork;

public sealed class AiUnitOfWork(AiDbContext context)
    : PostgreSqlUnitOfWork<AiDbContext>(context), IUnitOfWork
{
}
