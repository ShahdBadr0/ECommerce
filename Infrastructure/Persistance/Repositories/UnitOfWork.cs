using Domain.Contracts;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Persistance.Data;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private ConcurrentDictionary<string, object> _repositories;

        public UnitOfWork(AppDbContext dbContext ) 
        {
            _dbContext = dbContext;
            _repositories = new();
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {

            //return new GenericRepository<TEntity, TKey>(_dbContext);
            //Dictionary [collections]
            //KEY : Value
            //Repositories
            // Key
            // Product : new GenericReposiotry<Product, int>


            //var typeName= typeof(TEntity).Name; //Key
            //if (_repositories.ContainsKey(typeName))
            //{
            //    return(IGenericRepository<TEntity, TKey>) _repositories[typeName];
            //}
            //else
            //{
            //    var repo=new GenericRepsitory<TEntity,TKey> (_dbContext);
            //    _repositories.Add(typeName, repo);
            //    return(repo);
            //}

            return (IGenericRepository<TEntity, TKey>) _repositories.GetOrAdd(typeof(TEntity).Name, (_) => new GenericRepsitory<TEntity, TKey>(_dbContext));
        }

        public async Task<int> SaveChangesAsync() //Complete
        => await _dbContext.SaveChangesAsync();
    }
}
