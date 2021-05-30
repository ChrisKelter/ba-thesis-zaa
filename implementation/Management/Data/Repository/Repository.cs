using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Management.Data
{
    /// <summary>
    /// The <c>Repository</c> cass.
    /// Is the master class with the basic database queries.
    /// </summary>
    /// <remarks>All methods are running asynchronously</remarks>
    /// <typeparam name="TE">Entity Class</typeparam>
    /// <typeparam name="TK">Primary Key data type</typeparam>
    public abstract class Repository<TE, TK> : IRepository<TE, TK> where TE : class,new()
    {
        protected readonly ZaaDbContext _zaaDbContext;

        /// <inheritdoc />
        protected Repository(ZaaDbContext zaaDbContext)
        {
            this._zaaDbContext = zaaDbContext;
        }

        /// <summary>
        /// Loads all elements of the entity
        /// </summary>
        /// <returns>List of all elements of the Entity</returns>
        /// <exception cref="Exception">Query fails</exception>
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

        /// <summary>
        /// Loads a Entity identified by its primary key
        /// </summary>
        /// <param name="key">Primary key of the entity</param>
        /// <returns>Entity</returns>
        /// <exception cref="Exception">Query fails</exception>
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

        /// <summary>
        /// Creates a new element of the entity in the database
        /// </summary>
        /// <param name="entity">to create and save</param>
        /// <returns>Saved Entity</returns>
        /// <exception cref="Exception">Query fails</exception>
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

        
        /// <summary>
        /// Updates the values of the entity
        /// </summary>
        /// <param name="entity">The entity to update</param>
        /// <returns>The updated Entity</returns>
        /// <exception cref="Exception">failed to update</exception>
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
        
        /// <summary>
        /// Removes the entity from the database
        /// </summary>
        /// <param name="entity">The Entity to remove</param>
        /// <exception cref="Exception"></exception>
        public async Task Delete(TE entity)
        {
            if (!_zaaDbContext.Set<TE>().Contains(entity))
            {
                throw new Exception($"{nameof(entity)} could not be found to delete:");
            }

            _zaaDbContext.Set<TE>().Remove(entity);
            await _zaaDbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Checks if a entity with the primary already exits
        /// </summary>
        /// <param name="key">The primary to check</param>
        /// <returns>True if the an entity with the key exists</returns>
        public async Task<bool> Exists(TK key)
        {
            return await _zaaDbContext.Set<TE>().FindAsync(key) is not null;
        }
        
        /// <summary>
        /// Refetches all values of the entity from the database
        /// </summary>
        /// <param name="entity">Entity of which the values should be refetched</param>
        public async Task Reload(TE entity)
        {
            await _zaaDbContext.Entry(entity).ReloadAsync();
        }

        /// <summary>
        /// Loads elements from the database in pagination manner regarding the given parameters
        /// </summary>
        /// <param name="page">Page number of the current page</param>
        /// <param name="pageSize">Number of elements per page</param>
        /// <param name="orderBy">Property by which the elements should be sorted. If the value is null or the property does not exist the primary key wil be used</param>
        /// <param name="sortOrder">'asc' means that elements will be sorted in ascending oder and 'desc' means that the elements will be sorted in descending order</param>
        /// <returns>The List of Elements</returns>
        public async Task<List<TE>> Paged(int page, int pageSize, string? orderBy, string? sortOrder) =>
            await Paged(_zaaDbContext.Set<TE>().AsQueryable(), page, pageSize, orderBy, sortOrder);

        /// <inheritdoc cref="Paged" />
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

        /// <summary>
        /// Queries the number of elements which are stored in the database
        /// </summary>
        /// <returns>The number of elements that are stored</returns>
        public async Task<int> Count()
        {
            return await _zaaDbContext.Set<TE>().AsQueryable().CountAsync();
        }
    }
}