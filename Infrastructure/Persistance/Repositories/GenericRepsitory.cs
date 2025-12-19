using Domain;
using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Persistance.Data;
//GenericRepository<Product,int>
//GenericRepository<ProductBrand,int>
//GenericRepository<ProductType,int>
namespace Persistance.Repositories
{
    public class GenericRepsitory<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly AppDbContext _DbContext;
        public GenericRepsitory(AppDbContext DbContext)
        {
            _DbContext = DbContext;
        }

        public async Task AddAsync(TEntity entity) => await _DbContext.Set<TEntity>().AddAsync(entity);

        public async Task<int> CountAsync(Specification<TEntity> specification)
        => await ApplySpecification(specification).CountAsync();

        public void Delete(TEntity entity) => _DbContext.Set<TEntity>().Remove(entity);

        public async Task<IEnumerable<TEntity?>> GetAllAsync(bool asNoTracking = false)
            =>
            asNoTracking ?
            await _DbContext.Set<TEntity>().AsNoTracking().ToListAsync() //true
            : await _DbContext.Set<TEntity>().ToListAsync(); //false

        //_dbContext.Set<Product>().Include(P => P.ProductBrand).Include(P => P.ProductType).OrderBy(p => p.Name).ToListAsync()


        //FindAsync() => Seacrh Local Then Search in Database
        public async Task<IEnumerable<TEntity?>> GetAllAsync(Specification<TEntity> specification)
        {
            return await  ApplySpecification(specification).ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey id) => await _DbContext.Set<TEntity>().FindAsync(id);

        public async Task<TEntity?> GetByIdAsync(Specification<TEntity> specification)
        {
            return await SpecificationEvaluator.GetQuery<TEntity>(_DbContext.Set<TEntity>(), specification).FirstOrDefaultAsync(); ;
        }

        public void Update(TEntity entity) => _DbContext.Set<TEntity>().Update(entity);


        private IQueryable<TEntity> ApplySpecification(Specification<TEntity> specifications)
            => SpecificationEvaluator.GetQuery<TEntity>(_DbContext.Set<TEntity>(), specifications);
    }
}
