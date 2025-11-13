using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class ResumenRepository : Irepository<BaResumen>
    {
        private readonly BookDbContext _context;

        public ResumenRepository(BookDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BaResumen>> Get()
        => await _context.Resumen.ToListAsync();

        public async Task<BaResumen> GetById(int id)
       => await _context.Resumen.FindAsync(id);
        public async Task Add(BaResumen entity)
       => await _context.Resumen.AddAsync(entity);

        public void Update(BaResumen entity)
        {
            _context.Resumen.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(BaResumen entity)
        {
            _context.Resumen.Remove(entity);

        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public IEnumerable<BaResumen> Search(Func<BaResumen, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
