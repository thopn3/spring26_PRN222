using Microsoft.EntityFrameworkCore;
namespace Module2_ASP_NET_CoreEmpty_CodeFirst.Models
{
    public class PRN222DBContext: DbContext
    {
        public PRN222DBContext(DbContextOptions<PRN222DBContext> options) :base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
