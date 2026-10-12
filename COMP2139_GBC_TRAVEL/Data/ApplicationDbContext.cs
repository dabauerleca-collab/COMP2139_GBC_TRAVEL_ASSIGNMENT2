using COMP2139_GBC_TRAVEL.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_GBC_TRAVEL.Data;

public class ApplicationDbContext : DbContext
{
   public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
   {
      
   }
   public DbSet<Flight>  Flights { get; set; }
   
   public DbSet<Hotel>   Hotels { get; set; }
}