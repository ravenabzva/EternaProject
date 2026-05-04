


using Eterna.Models;
using Microsoft.EntityFrameworkCore;

namespace Eterna.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Service> Services { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options){}
    }
}
