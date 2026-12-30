using Microsoft.EntityFrameworkCore;
using Avtoservis.Core;

namespace DataAccessLayer
{
    /// <summary>
    /// контекст базы данных для работы через entity framework
    /// </summary>
    public class DBContext : DbContext
    {
        public DbSet<Part> Parts { get; set; } = null!;

        /// <summary>
        /// создать контекст и убедиться что база данных создана
        /// </summary>
        public DBContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=AvtoservisDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
