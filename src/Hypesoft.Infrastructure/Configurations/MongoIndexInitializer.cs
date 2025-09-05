using MongoDB.Driver;
using Hypesoft.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace Hypesoft.Infrastructure.Configurations;

public class MongoIndexInitializer
{
    private readonly IConfiguration _cfg;
    public MongoIndexInitializer(IConfiguration cfg) => _cfg = cfg;

    public async Task EnsureIndexesAsync(CancellationToken ct = default)
    {
        var cs = _cfg["Mongo:ConnectionString"]!;
        var dbName = _cfg["Mongo:Database"]!;
        var client = new MongoClient(cs);
        var db = client.GetDatabase(dbName);

        // Categories: unique em Name
        var categories = db.GetCollection<Category>("categories");
        var catIndex = new CreateIndexModel<Category>(
            Builders<Category>.IndexKeys.Ascending(c => c.Name),
            new CreateIndexOptions { Unique = true, Name = "ux_categories_name" }
        );
        await categories.Indexes.CreateOneAsync(catIndex, cancellationToken: ct);

        // Products: índices de leitura
        var products = db.GetCollection<Product>("products");
        var p1 = new CreateIndexModel<Product>(Builders<Product>.IndexKeys.Ascending(p => p.Name),
                                               new CreateIndexOptions { Name = "ix_products_name" });
        var p2 = new CreateIndexModel<Product>(Builders<Product>.IndexKeys.Ascending(p => p.CategoryId),
                                               new CreateIndexOptions { Name = "ix_products_categoryId" });
        await products.Indexes.CreateManyAsync(new[] { p1, p2 }, cancellationToken: ct);
    }
}
