using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FabroTimerAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Task> Tasks { get; set; }
    }
}
