using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specifications
{
    public class BaseSpecification<T>(Expression<Func<T, bool>>? criteria) : ISpecification<T>
    {
        public BaseSpecification() : this(null)
        {
            
        }
        public Expression<Func<T, bool>>? Criteria => criteria;

        public Expression<Func<T, int, object>>? OrderBy {  get; private set; }

        public List<Expression<Func<T, object>>> Includes => throw new NotImplementedException();

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool isPagingEnabled { get; private set; }

        public IQueryable<T> ApplyCriteria(IQueryable<T> query)
        {
            if (Criteria != null)
            {
                query = query.Where(criteria);
            }
            return query;
        }
    }
}
