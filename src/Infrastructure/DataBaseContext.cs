using Domain.Entities.Debtors;
using Domain.Entities.Debtors.WarnedDebtors;
using Domain.Entities.LastDebtors;
using Domain.Entities.Warnings;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class DataBaseContext:DbContext
    {
        public DbSet<Debtor> Debtors { get; set; }  
        public DbSet<LastDebtor> LastDebtors { get; set; }  
        public DbSet<Warning>  Warnings { get; set; }
        public DbSet<WarnedDebtor> WarnedDebtors { get; set; }

        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options) 
        { 
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var assembly = GetType().Assembly;
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);

            base.OnModelCreating(modelBuilder);

            if (Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory")
            {
                modelBuilder.Entity<Debtor>()
                    .Property(d => d.RowVersion)
                    .ValueGeneratedNever();
            }
        }
    }
}
