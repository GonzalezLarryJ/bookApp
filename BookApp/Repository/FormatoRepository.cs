using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BookApp.Repository
{
    public class FormatoRepository : Irepository<BaFormato>
    {
        private readonly BookDbContext _datos;
       
        public FormatoRepository(BookDbContext datos)
        {
            _datos = datos;
        }

        public async Task<IEnumerable<BaFormato>> Get() =>
            await _datos.Formatos.ToListAsync();

        public async Task<BaFormato> GetById(int id) =>
            await _datos.Formatos.FindAsync(id);
        
        public async Task Add(BaFormato entity) =>
            await _datos.Formatos.AddAsync(entity);
        

        public void Update(BaFormato entity)
        {
            _datos.Formatos.Attach(entity);
            _datos.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(BaFormato entity)
        {
            _datos.Formatos.Remove(entity);
        }

       

        public async Task Save()
        {
            await _datos.SaveChangesAsync();
        }

        public IEnumerable<BaFormato> Search(Func<BaFormato, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
