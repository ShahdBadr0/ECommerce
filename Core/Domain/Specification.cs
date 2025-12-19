using System.Linq.Expressions;

namespace Domain
{
    public abstract class Specification<T> where T : class
    {

        public Expression<Func<T, bool>>? Criteria { get; set; } //where(P=>P.Id)
        public List<Expression<Func<T, object>>> IncludeExpression { get; set; } = new();

        public Expression<Func<T, object>>? OrderBy { get; private set; }
        public Expression<Func<T, object>>? OrderByDescending { get; private set; }

        public int Take { get; private set; }
        public int Skip { get; private set; }
        public bool IsPaginated { get; private set; }
        protected Specification()
        {

        }
        protected Specification(Expression<Func<T, bool>>? criteria)
        {
            Criteria = criteria;
            //IncludeExpression=new List<Expression<Func<T, object>>>();
        }
        protected void AddInclude(Expression<Func<T, object>> expression)
           => IncludeExpression.Add(expression);

        protected void SetOrderBy(Expression<Func<T, object>> OrderExpression)
        {
            OrderBy = OrderExpression; // OrderBy(P=>P.Name)
        }

        protected void SetOrderByDescending(Expression<Func<T, object>> OrderExpression)
        {
            OrderByDescending = OrderExpression; // OrderByDescending(P=>P.Name)
        }
        protected void ApplyPagination(int PageIndex, int PageSize)
        {
            IsPaginated = true;
            Take = PageSize;
            Skip = (PageIndex - 1) * PageSize;
        }

        // _dbContext.Set<Product>()
        // .Where(Expression<Func<T, bool>>)   //Criteria
        // .Include(Expression<Func<T, object>>)  
        // .Include(Expression<Func<T, object>>)
        // .OrderBy(Expression<Func<T, Object>>)
        // .OrderByDescending(Expression<Func<T, Object>>)

    }

}


// dbContext. Set<Product>()
// .Where(Espression<Func< T, bool >>) //criteria
// .Include(Espression<Func< T, object >>)
// .Include(Espression<Func< T, object >>)
// .OrderBy(Espression<Func< T, object >>)

// Pagination
// skip , take ==> int