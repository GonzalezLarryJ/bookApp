using BookApp.Data;
using BookApp.Repository;
using System.Linq.Expressions;

namespace BookApp.IServces
{
    public interface ICodeGenerator<TEntity>where TEntity : class
    {
        Task<string> GenerateAsync(string prefix, Expression<Func<TEntity, string>> codeSelector);
    }
}
