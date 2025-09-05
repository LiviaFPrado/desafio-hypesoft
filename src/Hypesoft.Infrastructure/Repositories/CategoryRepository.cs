using Microsoft.EntityFrameworkCore;
using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Repositories;
using Hypesoft.Infrastructure.Data;

namespace Hypesoft.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;
    public CategoryRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Category c, CancellationToken ct) => await _db.Categories.AddAsync(c, ct);

    public async Task<Category?> GetByIdAsync(string id, CancellationToken ct) =>
        await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task UpdateAsync(Category c, CancellationToken ct)
    {
        _db.Categories.Update(c);
        await Task.CompletedTask; // aqui só marca que a entidade foi modificada
    }

    public async Task DeleteAsync(string id, CancellationToken ct)
    {
        var e = await GetByIdAsync(id, ct);
        if (e is not null) _db.Categories.Remove(e);
    }

    public IQueryable<Category> Query() => _db.Categories.AsQueryable();
}
