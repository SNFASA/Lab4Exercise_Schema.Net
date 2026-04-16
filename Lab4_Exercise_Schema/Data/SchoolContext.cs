using Lab4_Exercise_Schema.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab4_Exercise_Schema.Data
{
    public class SchoolContext : DbContext
    {
        // YOU MUST HAVE THIS CONSTRUCTOR:
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        // ... any other DbSets
    }
}