using BasicApiProject.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicApiProject.Data
{
    public class BasicApiContext:DbContext
    {
        public BasicApiContext(DbContextOptions<BasicApiContext> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
    }

}