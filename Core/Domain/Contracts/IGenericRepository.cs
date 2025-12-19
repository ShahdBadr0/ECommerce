using Domain.Entities;

namespace Domain.Contracts
{
    //GenericRepository<Product>
    //GenericRepository<ProductBrand>
    //GenericRepository<ProductType>
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        //GetById , GetAll , Update , Add , Delete
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<IEnumerable<TEntity?>> GetAllAsync(bool asNoTracking=false);
        Task<TEntity?> GetByIdAsync(Specification<TEntity> specification);
        Task<int> CountAsync(Specification<TEntity> specification);
        Task<IEnumerable<TEntity?>> GetAllAsync(Specification<TEntity> specification);
        Task AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);

    }
}
