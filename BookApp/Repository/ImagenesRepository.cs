using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class ImagenesRepository : Irepository<BaImagenes>
    {
        BookDbContext _context;
        public ImagenesRepository(BookDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BaImagenes>> Get() =>
            await _context.Imagenes.ToListAsync();


        public async Task<BaImagenes> GetById(int id) =>
            await _context.Imagenes.FindAsync(id);
        

        public async Task Add(BaImagenes entity)=>
            await _context.Imagenes.AddAsync(entity);
        
        public void Update(BaImagenes entity)
        {
            _context.Imagenes.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }
        public void Delete(BaImagenes entity)
        {
            _context.Imagenes.Remove(entity);
        }

        
        public async Task Save()
        {
           await _context.SaveChangesAsync();
        }

        public IEnumerable<BaImagenes> Search(Func<BaImagenes, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
