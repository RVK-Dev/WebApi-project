using Entity.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Tests.Fixtures;

public sealed class SqliteDbFixture : IDisposable
{
    private readonly SqliteConnection connection = new("DataSource=:memory:");
    private readonly DbContextOptions<StoreExContext> options;

    public SqliteDbFixture()
    {
        connection.Open();
        options = new DbContextOptionsBuilder<StoreExContext>()
            .UseSqlite(connection)
            .Options;

        using var db = CreateContext();
        db.Database.EnsureCreated();
    }

    public StoreExContext CreateContext() => new(options);

    public SeededData ResetAndSeed()
    {
        using var db = CreateContext();
        TestData.Clear(db);
        return TestData.Seed(db);
    }

    public void Dispose() => connection.Dispose();
}
