using Hermandad.BackEnd.Core.Domain.Entities;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Repositories;
using Hermandad.BackEnd.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hermandad.BackEnd.Infrastructure.Repositories
{
    public class HermanoRepository : IHermanoRepository
    {
        private readonly HermandadDbContext _db;

        public HermanoRepository(HermandadDbContext db)
        {
            _db = db;
        }

        public async Task<PagedResult<Hermano>> GetPagedAsync(PagedQuery query)
        {
            var q = _db.Hermanos.Where(h => h.Enabled);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.ToLower();
                q = q.Where(h =>
                    h.Nombre.ToLower().Contains(search) ||
                    h.Apellidos.ToLower().Contains(search) ||
                    h.Direccion.ToLower().Contains(search));
            }

            q = query.SortField?.ToLower() switch
            {
                "nombre" => query.SortDirection == "desc"
                    ? q.OrderByDescending(h => h.Nombre)
                    : q.OrderBy(h => h.Nombre),
                _ => query.SortDirection == "desc"
                    ? q.OrderByDescending(h => h.Apellidos)
                    : q.OrderBy(h => h.Apellidos)
            };

            var totalCount = await q.CountAsync();

            var data = await q
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Hermano>
            {
                Data = data,
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<Hermano> GetByIdAsync(int id)
        {
#pragma warning disable CS8603
            return await _db.Hermanos.FindAsync(id);
#pragma warning restore CS8603
        }

        public async Task<int> CreateAsync(Hermano entity)
        {
            _db.Hermanos.Add(entity);
            await _db.SaveChangesAsync();
            return entity.HermanoId;
        }

        public async Task UpdateAsync(Hermano entity)
        {
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Hermanos.FindAsync(id);
            if (entity != null)
            {
                entity.Enabled = false;
                await _db.SaveChangesAsync();
            }
        }
    }
}