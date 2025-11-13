using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class UbicacionesRepository : Irepository<BaUbicaciones>
    {
        private readonly BookDbContext _context;
        public UbicacionesRepository(BookDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BaUbicaciones>> Get()
        => await _context.Ubancaciones.ToListAsync();

        public async Task<BaUbicaciones> GetById(int id)
        => await _context.Ubancaciones.FindAsync(id);
        public async Task Add(BaUbicaciones entity)
        => await _context.Ubancaciones.AddAsync(entity);

        public void Update(BaUbicaciones entity)
        {
           _context.Attach(entity);
           _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(BaUbicaciones entity)
        {
            _context.Ubancaciones.Remove(entity);
        }


        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public IEnumerable<BaUbicaciones> Search(Func<BaUbicaciones, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
