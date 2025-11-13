using BookApp.Data;
using BookApp.IServces;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class PersonRepository : Irepository<BaPerson>
    {
        private readonly BookDbContext _context;
        
        public async Task<IEnumerable<BaPerson>> Get()=>
            await _context.Persons.ToListAsync();


        public async Task<BaPerson> GetById(int id) =>
            await _context.Persons.FindAsync(id);
       
        public async Task Add(BaPerson entity)=>
            await _context.Persons.AddAsync(entity);
        
        public void Update(BaPerson entity)
        {
            _context.Persons.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }
        public void Delete(BaPerson entity)
        {
            _context.Persons.Remove(entity);
        }

       

        public async Task Save()
        {
            await _context.SaveChangesAsync();  
        }

        public IEnumerable<BaPerson> Search(Func<BaPerson, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
