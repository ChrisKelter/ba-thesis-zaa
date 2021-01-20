using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Management.Data
{
    public abstract class Repository<TE, TK> : IRepository<TE, TK> where TE : class, new()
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
                return await _zaaDbContext.Set<TE>().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't retrieve entities: {ex.Message}");
            }
        }

        public async Task<TE> Get(TK key)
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
            if (entity is null)
            {
                throw new ArgumentNullException($"{nameof(Add)} entity must not be null");
            }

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
            if (entity is null)
            {
                throw new ArgumentNullException($"{nameof(Update)} entity must not be null");
            }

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

        public async Task<TE> Delete(TE entity)
        {
            if (entity is null)
            {
                throw new ArgumentNullException($"{nameof(Delete)} entity must not be null");
            }

            if (!_zaaDbContext.Set<TE>().Contains(entity))
            {
                throw new Exception($"{nameof(entity)} could not be found to delete:");
            }

            _zaaDbContext.Set<TE>().Remove(entity);
            await _zaaDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> Exists(TK key)
        {
            return await _zaaDbContext.Set<TE>().FindAsync(key) != null;
        }

        public async Task Reload(TE entity)
        {
            await _zaaDbContext.Entry(entity).ReloadAsync();
        }
    }
}