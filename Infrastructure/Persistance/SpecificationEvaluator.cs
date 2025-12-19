using Domain;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;


namespace Persistance
{
   public  static class SpecificationEvaluator
    {
        public static IQueryable<T> GetQuery<T>(
            IQueryable<T> inputQuery, Specification<T> specifications) where T : class
        {
            var query = inputQuery;  //_dbContext.Set<Product>()

            if (specifications.Criteria is not null)  // p => p.Id == 1
                query = query.Where(specifications.Criteria);
            // _dbContext.Set<Product>().Where(p => p.Id == 1)

            // Includes
            // P => P.ProductBrand
            // P => P.ProductType

            ///foreach (var item in specifications.IncludeExpressions)
            ///    query = query.Include(item);

            query = specifications.IncludeExpression.Aggregate(
                query,
                (currentQuery, includeExpression) => currentQuery.Include(includeExpression));


            // _dbContext.Set<Product>().Where(p => p.Id == 1).Include(ProductBrand)
            // _dbContext.Set<Product>().Where(p => p.Id == 1).Include(ProductBrand).Include(ProductType)

            if (specifications.OrderBy is not null)
                query = query.OrderBy(specifications.OrderBy);

            // _dbContext.Set<Product>().Where(p => p.Id == 1).Include(ProductBrand).Include(ProductType).OrderBy(p => p.Name)

            else if (specifications.OrderByDescending is not null)
                query = query.OrderByDescending(specifications.OrderByDescending);

            if(specifications.IsPaginated)
                query = query.Skip(specifications.Skip).Take(specifications.Take);

            return query;
            // _dbContext.Set<Product>().Where(p => p.Id == 1).Include(ProductBrand).Include(ProductType)
        }

    }
}


// _dbContext.Set<T>  => InputQuery
// .Where(P => P.Id)