using System.Linq.Expressions;

namespace LogisticalApi.Models
{
    public class MongoDbCommonFilter<T>
    {
        public string FilterName;
        public Expression<Func<T, object>> Field;
    }
}
