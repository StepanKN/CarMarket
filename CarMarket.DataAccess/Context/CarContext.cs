using CarMarket.Domains.Entities.Car;
using Microsoft.EntityFrameworkCore;

namespace CarMarket.DataAccess.Context
{
    public class CarContext : DbContext
    {
        public DbSet<CarData> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DbSession.ConnectionStrings);
        }
    }
}
