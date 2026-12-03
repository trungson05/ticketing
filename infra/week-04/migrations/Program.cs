using Microsoft.EntityFrameworkCore;
using Week4.Data;

if (args is not ["apply"] || string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WEEK4_PG_PASSWORD")))
{
    Console.Error.WriteLine("Đặt WEEK4_PG_PASSWORD và chạy dotnet run -- apply để áp dụng migration Tuần 4.");
    return 1;
}

await using var main = DataConfiguration.MainDatabase();
await main.Database.MigrateAsync();
Console.WriteLine("ticketing_main: OK");

for (int shard = 0; shard < 2; shard++)
{
    await using var database = DataConfiguration.ShardDatabase(shard);
    await database.Database.MigrateAsync();
    Console.WriteLine($"ticketing_shard{shard}: OK");
}
return 0;
