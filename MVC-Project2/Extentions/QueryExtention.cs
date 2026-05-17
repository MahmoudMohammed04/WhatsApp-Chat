using System.Linq.Expressions;

namespace MVC_Project2.Extentions
{
    public static class QueryExtention
    {
        public static IQueryable<T> WhereIf<T>(
            this IQueryable<T> query,
            bool condition,
            Expression<Func<T, bool>> predicate)
        {
            return condition ? query.Where(predicate) : query;
        }
    }
}
