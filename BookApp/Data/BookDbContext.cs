using BookApp.Models;
using Microsoft.EntityFrameworkCore;


namespace BookApp.Data
{
    public class BookDbContext:DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }
        public DbSet<BaBooks>Books { get; set; }
        public DbSet<BaPerson> Persons { get; set; }
        public DbSet<BaUser> Users { get; set; }
        public DbSet<BaResumen> Resumen { get; set; }
        public DbSet<BaAutors> Autors { get; set; }
        public DbSet<BaEditoriales> Editoriales { get; set; }
        public DbSet<BaUbicaciones> Ubancaciones { get; set; }
        public DbSet<BaImagenes> Imagenes { get; set; }
        public DbSet<BaFormato> Formatos { get; set; }
        public DbSet<BaCategoria> Categorias { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

    }
}
