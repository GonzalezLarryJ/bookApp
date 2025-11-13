using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class UserRepository : Irepository<BaUser>
    {
        private readonly BookDbContext _data;
        public UserRepository(BookDbContext data)
        {
           _data = data; 
        }
        public async Task<IEnumerable<BaUser>> Get()
        => await _data.Users.ToListAsync();

        public async Task<BaUser> GetById(int id)
        => await _data.Users.FindAsync(id);

        public async Task Add(BaUser entity)
        => await _data.AddAsync(entity);

        public void Update(BaUser entity)
        {
            _data.Attach(entity);
            _data.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(BaUser entity)
        {
            _data.Users.Remove(entity);
        }

        

        public async Task Save()
        {
            await _data.SaveChangesAsync();
        }

        public IEnumerable<BaUser> Search(Func<BaUser, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
