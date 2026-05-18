using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class DatabaseContext : DbContext
    {
        public DbSet<TypeDirectory> TypeDirectories { get; set; }
        public DbSet<CreatureDirectory> CreatureDirectories { get; set; }

        // Конструктор оставляем для возможности настройки через Dependency Injection
        public DatabaseContext() { }

        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=atlas_db;Username=postgres;Password=1234");
            }
        }
    }
}
