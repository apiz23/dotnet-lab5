using Microsoft.EntityFrameworkCore;
using Lab5.Models; 

namespace Lab5.Data  
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Chore> Chores { get; set; }
    }
}