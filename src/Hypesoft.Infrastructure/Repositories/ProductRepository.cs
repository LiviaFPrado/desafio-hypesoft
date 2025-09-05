using Microsoft.EntityFrameworkCore;
using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Repositories;
using Hypesoft.Infrastructure.Data;

namespace Hypesoft.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Product p, CancellationToken ct) => await _db.Products.AddAsync(p, ct);
    public async Task<Product?> GetByIdAsync(string id, CancellationToken ct) =>
        await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task UpdateAsync(Product p, CancellationToken ct) { _db.Products.Update(p); await Task.CompletedTask; }
    public async Task DeleteAsync(string id, CancellationToken ct)
    {
        var e = await GetByIdAsync(id, ct);
        if (e is not null) _db.Products.Remove(e);
    }
    public IQueryable<Product> Query() => _db.Products.AsNoTracking();
}
