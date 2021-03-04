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
            return await _zaaDbContext.Set<TE>().FindAsync(key) is not  null;
        }

        public async Task Reload(TE entity)
        {
            await _zaaDbContext.Entry(entity).ReloadAsync();
        }

        /**
         * https://entityframeworkcore.com/knowledge-base/34899933/sorting-using-property-name-as-string
         */
        public async Task<List<TE>> Paged(int page, int pageSize, string? orderBy, string? sortOrder)
        {
            // TODO case insensitive check of p.Name = orderBy
            bool orderPropertyExists = typeof(TE).GetProperties().Any(p => p.Name.ToLower() == orderBy?.ToLower());
            if (orderBy is not null && orderPropertyExists)
            {
                if (sortOrder == "desc")
                {
                    return await _zaaDbContext.Set<TE>()
                        .PagedDescending(page, pageSize, orderBy)
                        .ToListAsync();
                }
                
                return await _zaaDbContext.Set<TE>()
                    .Paged(page, pageSize, orderBy)
                    .ToListAsync();
                
            }

            var keyProperty = typeof(TE).GetTypeInfo().GetProperties()
                .FirstOrDefault(p => Attribute.GetCustomAttribute(p, typeof(KeyAttribute)) is not null);
            if (keyProperty is null && typeof(TE).BaseType == typeof(IdentityUser))
            {
                keyProperty = typeof(TE).GetTypeInfo().GetProperties().FirstOrDefault(p =>
                    Attribute.GetCustomAttributes(p).Any(a => a is PersonalDataAttribute));
            }
            

            if (keyProperty is not null)
            {
                if (sortOrder == "desc")
                {
                    return await _zaaDbContext.Set<TE>()
                        .PagedDescending(page, pageSize, keyProperty.Name)
                        .ToListAsync();
                }
                
                return await _zaaDbContext.Set<TE>()
                    .Paged(page, pageSize, keyProperty.Name)
                    .ToListAsync();
            }

            return Enumerable.Empty<TE>().ToList();
        }

        protected async Task<List<TE>> Paged(IQueryable<TE> queryable, int page, int pageSize, string? orderBy, string? sortOrder)
        {
            bool orderPropertyExists = typeof(TE).GetProperties().Any(p => p.Name == orderBy);
            if (orderBy is not null && orderPropertyExists)
            {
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

            var keyProperty = typeof(Product).GetTypeInfo().GetProperties()
                .FirstOrDefault(p => Attribute.GetCustomAttribute(p, typeof(KeyAttribute)) is not null);
            if (keyProperty is not null)
            {
                if (sortOrder == "desc")
                {
                    return await queryable
                        .PagedDescending(page, pageSize, keyProperty.Name)
                        .ToListAsync();
                }
                
                return await queryable
                    .Paged(page, pageSize, keyProperty.Name)
                    .ToListAsync();
            }

            return Enumerable.Empty<TE>().ToList();
        }

        public async Task<int> Count()
        {
            return await _zaaDbContext.Set<TE>().AsQueryable().CountAsync();
        }
    }
}