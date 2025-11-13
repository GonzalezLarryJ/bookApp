using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BookApp.Repository
{
    public class CategoriaRepository : Irepository<BaCategoria>
    {
        private readonly BookDbContext _datos;
        public CategoriaRepository(BookDbContext datos)
        {
            _datos = datos;
        }

        public async Task<IEnumerable<BaCategoria>> Get() =>
            await _datos.Categorias.ToArrayAsync();

        public async Task<BaCategoria> GetById(int id) =>
            await _datos.Categorias.FindAsync(id);
        public async Task Add(BaCategoria entity) =>
            await _datos.Categorias.AddAsync(entity);

        public void Update(BaCategoria entity)
        {
            _datos.Categorias.Attach(entity);
            _datos.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(BaCategoria entity)
        {
            _datos.Remove(entity);
        }

       

        public async Task Save()
        {
            await _datos.SaveChangesAsync();
        }

        public IEnumerable<BaCategoria> Search(Func<BaCategoria, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
