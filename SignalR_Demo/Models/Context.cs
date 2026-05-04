using Microsoft.EntityFrameworkCore;

namespace SignalR_Demo.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {

        }
        public DbSet<Courses> courses { get; set; }
    }
}
