using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;
using Pgvector.EntityFrameworkCore;

namespace Week4.Data;

internal static class DataConfiguration
{
    internal static void UseSnakeCaseColumns(ModelBuilder model)
    {
        foreach (var entity in model.Model.GetEntityTypes())
        foreach (var property in entity.GetProperties())
            property.SetColumnName(JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name));
    }

    private static string Connection(string database, int port) => new NpgsqlConnectionStringBuilder
    {
        Host = "127.0.0.1",
        Port = port,
        Database = database,
        Username = "ticketing",
        Password = Environment.GetEnvironmentVariable("WEEK4_PG_PASSWORD"),
        IncludeErrorDetail = false
    }.ConnectionString;

    internal static MainContext MainDatabase() => new(new DbContextOptionsBuilder<MainContext>()
        .UseNpgsql(Connection("ticketing_main", 55440), pg => pg.UseVector()).Options);

    internal static ShardContext ShardDatabase(int shard) => new(new DbContextOptionsBuilder<ShardContext>()
        .UseNpgsql(Connection($"ticketing_shard{shard}", 55441 + shard)).Options);
}

public class MainFactory : IDesignTimeDbContextFactory<MainContext>
{
    public MainContext CreateDbContext(string[] args) => DataConfiguration.MainDatabase();
}

public class ShardFactory : IDesignTimeDbContextFactory<ShardContext>
{
    public ShardContext CreateDbContext(string[] args) => DataConfiguration.ShardDatabase(0);
}
