using BookApp.Data;
using BookApp.DTO_s;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class AutorRepository : Irepository<BaAutors>
    {
        private readonly BookDbContext _db;

        public AutorRepository(BookDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<BaAutors>> Get() =>
            await _db.Autors.ToListAsync();

        public async Task<BaAutors> GetById(int id) =>
            await _db.Autors.FindAsync(id);
        public async Task Add(BaAutors entity)=>
            await _db.Autors.AddAsync(entity);

        
        public async Task Save()
        {
            await _db.SaveChangesAsync();
        }

        public void Update(BaAutors entity)
        {
            _db.Autors.Attach(entity);
            _db.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(BaAutors entity)
        {
            _db.Autors.Remove(entity);
        }

        public IEnumerable<BaAutors> Search(Func<BaAutors, bool> filter) =>
            _db.Autors.Where(filter).ToList();
    }
}
