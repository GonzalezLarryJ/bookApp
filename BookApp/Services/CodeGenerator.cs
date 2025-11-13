using BookApp.Data;
using BookApp.IServces;
using BookApp.Repository;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BookApp.Services
{
    public class CodeGenerator<TEntity> : ICodeGenerator<TEntity> where TEntity : class
    {
        //private readonly BookDbContext _context;
        private readonly Irepository<TEntity> _repo;

        public CodeGenerator(Irepository<TEntity> repo)
        {
            _repo = repo;
        }
        
        public async Task<string> GenerateAsync(string prefix, Expression<Func<TEntity, string>> codeSelector)
        {
            // Busca el último código que empiece con el prefijo (por ejemplo "B")
            var code = await _repo.Get();
            var lastCode = code
                .Select(codeSelector.Compile())
                .Where(c => !string.IsNullOrWhiteSpace(c) && c.StartsWith(prefix))
                .Select(c => int.TryParse(c[prefix.Length..], out var n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();

            return $"{prefix}{(lastCode+1):D3}";

        }

        private static Expression<Func<TEntity, bool>> BuildStartsWithExpression(
        Expression<Func<TEntity, string>> selector, string prefix)
        {
            var parameter = selector.Parameters[0];

            // Construimos la llamada a StartsWith
            var body = Expression.Call(
                selector.Body,
                typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) })!,
                Expression.Constant(prefix)
            );

            return Expression.Lambda<Func<TEntity, bool>>(body, parameter);
        }
    }
}
