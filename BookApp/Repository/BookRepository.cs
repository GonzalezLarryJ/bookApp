using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class BookRepository : Irepository<BaBooks>
    {
        private readonly BookDbContext _db;
        public BookRepository(BookDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<BaBooks>> Get()
            => await _db.Books.ToListAsync();


        public async Task<BaBooks> GetById(int id) =>
            await _db.Books.FindAsync(id);

        public async Task Add(BaBooks entity) => 
            await _db.Books.AddAsync(entity);

        public void Delete(BaBooks entity)
        {
            _db.Books.Remove(entity);
        }

        public void Update(BaBooks entity)
        {
            _db.Books.Attach(entity);
            _db.Entry(entity).State = EntityState.Modified;
        }

        public async Task Save()
        {
            await _db.SaveChangesAsync(); 
        }

        public IEnumerable<BaBooks> Search(Func<BaBooks, bool> filter)
        => _db.Books.Where(filter).ToList();
    }
}
