using Microsoft.EntityFrameworkCore;
using UnitOfWorkAndGenericRepository.Models;

namespace UnitOfWorkAndGenericRepository.Context;

public class SchoolDbContext:DbContext
{
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Student> Students { get; set; }

        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public SchoolDbContext()
        {
        }
}