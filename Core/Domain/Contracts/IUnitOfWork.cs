using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        // saveChanges ==> Complete
        Task<int> SaveChangesAsync();

        //Signature for function will return an instance of class that implement IGenericRepo
        // new GenericRepository<ProductBrand, int>
        // new GenericRepository<ProductType,int>

        IGenericRepository<TEntity,TKey> GetRepository<TEntity,TKey>() where TEntity:BaseEntity<TKey>;
    }
}
