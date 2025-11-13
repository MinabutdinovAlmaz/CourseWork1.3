using Microsoft.EntityFrameworkCore;

namespace Mpicw
{
    class DataBaseConnection : DbContext
    {
        public DbSet<Raspisanie> Raspisaniya { get; set; }
        public DbSet<Stancia> Stancii { get; set; }
        public DbSet<Poezd> Poezda { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Настройка подключения к базе данных
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=cw1.2;Trusted_Connection=True;");
        }
    }
}