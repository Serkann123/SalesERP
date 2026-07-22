namespace SalesERP.Api.Tests.PostgreSql;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class PostgreSqlCollection : ICollectionFixture<PostgreSqlApiFactory>
{
    public const string Name = "PostgreSQL Docker integration";
}
