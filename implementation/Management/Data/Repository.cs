using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Management.Data
{
    public abstract class Repository<TE, TK> : IRepository<TE, TK> where TE : class,new()
    {
        protected readonly ZaaDbContext _zaaDbContext;

        protected Repository(ZaaDbContext zaaDbContext)
        {
            this._zaaDbContext = zaaDbContext;
        }

        public async Task<List<TE>> GetAll()
        {
            try
            {
                return await _zaaDbContext.Set<TE>().AsQueryable().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't retrieve entities: {ex.Message}");
            }
        }

        public async Task<TE?> Get(TK key)
        {
            try
            {
                return await _zaaDbContext.Set<TE>().FindAsync(key);
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't retrieve entity: {ex.Message}");
            }
        }

        public async Task<TE> Add(TE entity)
        {
            try
            {
                await _zaaDbContext.AddAsync(entity);
                await _zaaDbContext.SaveChangesAsync();

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"{nameof(entity)} could not be saved: {ex.Message}");
            }
        }

        public async Task<TE> Update(TE entity)
        {
            try
            {
                _zaaDbContext.Update(entity);
                await _zaaDbContext.SaveChangesAsync();

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"{nameof(entity)} could not be updated: {ex.Message}");
            }
        }

        public async Task Delete(TE entity)
        {
            if (!_zaaDbContext.Set<TE>().Contains(entity))
            {
                throw new Exception($"{nameof(entity)} could not be found to delete:");
            }

            _zaaDbContext.Set<TE>().Remove(entity);
            await _zaaDbContext.SaveChangesAsync();
        }

        public async Task<bool> Exists(TK key)
        {
            return await _zaaDbContext.Set<TE>().FindAsync(key) is not null;
        }

        public async Task Reload(TE entity)
        {
            await _zaaDbContext.Entry(entity).ReloadAsync();
        }

        /**
         * https://entityframeworkcore.com/knowledge-base/34899933/sorting-using-property-name-as-string
         */
        public async Task<List<TE>> Paged(int page, int pageSize, string? orderBy, string? sortOrder) =>
            await Paged(_zaaDbContext.Set<TE>().AsQueryable(), page, pageSize, orderBy, sortOrder);

        protected async Task<List<TE>> Paged(IQueryable<TE> queryable, int page, int pageSize, string? orderBy,
            string? sortOrder)
        {
            var orderPropertyExists = orderBy is not null && typeof(TE).GetProperties()
                .Any(p => string.Equals(p.Name, orderBy, StringComparison.OrdinalIgnoreCase));

            if (orderBy is null || !orderPropertyExists)
            {
                orderBy = "id";
            }

            if (sortOrder == "desc")
            {
                return await queryable
                    .PagedDescending(page, pageSize, orderBy)
                    .ToListAsync();
            }

            return await queryable
                .Paged(page, pageSize, orderBy)
                .ToListAsync();
        }

        public async Task<int> Count()
        {
            return await _zaaDbContext.Set<TE>().AsQueryable().CountAsync();
        }
    }
}