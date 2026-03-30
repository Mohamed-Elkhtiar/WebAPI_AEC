using Microsoft.EntityFrameworkCore;

namespace WebAPI_AEC.Models
{
    public class Context:DbContext
    {

      
        public DbSet<Category> Categories { get; set; }
        public Context(DbContextOptions<Context> options):base(options)
        {
            
        }
    }
}
