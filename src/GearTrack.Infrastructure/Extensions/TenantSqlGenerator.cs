using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using Npgsql.EntityFrameworkCore.PostgreSQL.Migrations;

public class TenantSqlGenerator : NpgsqlMigrationsSqlGenerator
{
    public TenantSqlGenerator(MigrationsSqlGeneratorDependencies dependencies, INpgsqlSingletonOptions options)
        : base(dependencies, options) { }

    protected override void Generate(CreateTableOperation operation, IModel model, MigrationCommandListBuilder builder, bool terminate)
    {
        base.Generate(operation, model, builder, terminate);

        // Jeśli nowa tabela ma kolumnę TenantId, doklejamy SQL od RLS
        if (operation.Columns.Any(c => c.Name == "TenantId"))
        {
            builder.Append($@"
                ALTER TABLE ""{operation.Name}"" ENABLE ROW LEVEL SECURITY;
                ALTER TABLE ""{operation.Name}"" FORCE ROW LEVEL SECURITY;
                CREATE POLICY tenant_isolation ON ""{operation.Name}""
                    USING (""TenantId"" = current_setting('app.tenant_id', true)::uuid)
                    WITH CHECK (""TenantId"" = current_setting('app.tenant_id', true)::uuid);
            ").EndCommand();
        }
    }
}