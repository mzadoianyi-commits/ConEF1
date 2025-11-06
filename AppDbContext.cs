using ConsoleEF.DAL;
using Microsoft.EntityFrameworkCore;

namespace ConsoleEF
{
    public class AppDbContext : DbContext
    {
        private string ConnectionString =>
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Students_1;Integrated Security=True;Connect Timeout=30;";
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }
}
