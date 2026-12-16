using Microsoft.EntityFrameworkCore;
using Core;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Контекст базы данных
    /// </summary>
    public class DataContext : DbContext
    {
        public DataContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=C:\\Users\\Maydar\\source\\repos\\Sims1\\sims.db");
            }
        }

        public DbSet<Sim> Sims { get; set; }
    }
}