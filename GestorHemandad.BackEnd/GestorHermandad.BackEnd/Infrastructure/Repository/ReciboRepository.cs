using Hermandad.BackEnd.Core.Domain.Entities;
using Hermandad.BackEnd.Core.Domain.Models;
using Hermandad.BackEnd.Core.Domain.Repositories;
using Hermandad.BackEnd.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hermandad.BackEnd.Infrastructure.Repositories
{
    public class ReciboRepository : IReciboRepository
    {
        private readonly HermandadDbContext _db;

        public ReciboRepository(HermandadDbContext db)
        {
            _db = db;
        }

        public async Task<PagedResult<Recibo>> GetPagedAsync(PagedQuery query)
        {
            var q = _db.Recibos
                .Include(r => r.Hermano)
                .Where(r => r.Enabled);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.ToLower();
                q = q.Where(r =>
                    r.Concepto!.ToLower().Contains(search) ||
                    r.Hermano!.Nombre.ToLower().Contains(search) ||
                    r.Hermano!.Apellidos.ToLower().Contains(search));
            }

            q = query.SortField?.ToLower() switch
            {
                "nombrehermano" => query.SortDirection == "desc"
                    ? q.OrderByDescending(r => r.Hermano!.Apellidos)
                    : q.OrderBy(r => r.Hermano!.Apellidos),
                _ => query.SortDirection == "desc"
                    ? q.OrderByDescending(r => r.FechaEmision)
                    : q.OrderBy(r => r.FechaEmision)
            };

            var totalCount = await q.CountAsync();

            var data = await q
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Recibo>
            {
                Data = data,
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<Recibo>> GetPagedByHermanoIdAsync(int hermanoId, PagedQuery query)
        {
            var q = _db.Recibos
                .Include(r => r.Hermano)
                .Where(r => r.HermanoId == hermanoId && r.Enabled);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.ToLower();
                q = q.Where(r => r.Concepto!.ToLower().Contains(search));
            }

            q = query.SortField?.ToLower() switch
            {
                "nombrehermano" => query.SortDirection == "desc"
                    ? q.OrderByDescending(r => r.Hermano!.Apellidos)
                    : q.OrderBy(r => r.Hermano!.Apellidos),
                _ => query.SortDirection == "desc"
                    ? q.OrderByDescending(r => r.FechaEmision)
                    : q.OrderBy(r => r.FechaEmision)
            };

            var totalCount = await q.CountAsync();

            var data = await q
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Recibo>
            {
                Data = data,
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<IEnumerable<Recibo>> GetByHermanoIdAsync(int hermanoId)
            => await _db.Recibos
                .Include(r => r.Hermano)
                .Where(r => r.HermanoId == hermanoId && r.Enabled)
                .ToListAsync();

        public async Task<Recibo> GetByIdAsync(int id)
        {
#pragma warning disable CS8603
            return await _db.Recibos
                .Include(r => r.Hermano)
                .FirstOrDefaultAsync(r => r.ReciboId == id);
#pragma warning restore CS8603
        }

        public async Task<int> CreateAsync(Recibo entity)
        {
            _db.Recibos.Add(entity);
            await _db.SaveChangesAsync();
            return entity.ReciboId;
        }

        public async Task UpdateAsync(Recibo entity)
        {
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Recibos.FindAsync(id);
            if (entity != null)
            {
                entity.Enabled = false;
                await _db.SaveChangesAsync();
            }
        }
    }
}