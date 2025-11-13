using BookApp.Data;
using BookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Repository
{
    public class EditorialesRepository : Irepository<BaEditoriales>
    {
        private readonly BookDbContext _context;
        public EditorialesRepository(BookDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BaEditoriales>> Get() =>
            await _context.Editoriales.ToListAsync();

        public async Task<BaEditoriales> GetById(int id) =>
            await _context.Editoriales.FindAsync(id);
        
        public async Task Add(BaEditoriales entity) =>
            await _context.Editoriales.AddAsync(entity);
        

        public void Update(BaEditoriales entity)
        {
            _context.Editoriales.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(BaEditoriales entity)
        {
            _context.Editoriales.Remove(entity);
        }

      

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public IEnumerable<BaEditoriales> Search(Func<BaEditoriales, bool> filter)
        {
            throw new NotImplementedException();
        }
    }
}
