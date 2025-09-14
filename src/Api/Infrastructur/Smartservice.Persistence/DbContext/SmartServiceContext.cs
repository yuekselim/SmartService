using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SmartService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Persistence
{
    public class SmartServiceContext:DbContext
    {
        public const string DEFAULT_SCHEMA = "bc";
        public SmartServiceContext()
        {
            
        }
        public SmartServiceContext(DbContextOptions options):base(options)
        {
            
        }

        public DbSet<Destination> Destinations { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RequestLog> RequestLogs { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        var connectionString = configuration.GetConnectionString("BlueCoreMigrator");
        //        optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
        //        {
        //            sqlOptions.MigrationsAssembly(typeof(SmartServiceContext).Assembly.GetName().Name).EnableRetryOnFailure();
        //        });
        //    }
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        //public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        //{
        //    var entries = ChangeTracker.Entries()
        //        .Where(e => e.Entity is Destination || e.Entity is Route || e.Entity is User)
        //        .ToList();
        //    var utcNow = DateTimeOffset.UtcNow;
        //    foreach (var entry in entries)
        //    {
        //        if (entry.State == EntityState.Added)
        //        {
        //            if (entry.Property("CreatedAt") != null)
        //            {
        //                entry.Property("CreatedAt").CurrentValue = utcNow;
        //            }
        //        }
        //        else if (entry.State == EntityState.Modified)
        //        {
        //            if (entry.Property("UpdatedAt") != null)
        //            {
        //                entry.Property("UpdatedAt").CurrentValue = utcNow;
        //            }
        //        }
        //    }
        //    return base.SaveChangesAsync(cancellationToken);
        //}
    }
}
