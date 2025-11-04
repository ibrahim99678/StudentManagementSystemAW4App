using Microsoft.EntityFrameworkCore;
using StudentManagementSystemAW4.Models;

namespace StudentManagementSystemAW4.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
    
    }
}

