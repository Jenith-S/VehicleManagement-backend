using Microsoft.EntityFrameworkCore;
using VehicleManagement.Controllers.Domain.Enities;

namespace VehicleManagement.Infrastructure
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles { get; set; }

        public DbSet<VehicleInsurance> VehicleInsurances { get; set; }
    }
}
