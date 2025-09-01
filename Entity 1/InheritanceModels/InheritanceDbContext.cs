using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1.InheritanceModels
{
    internal class InheritanceDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database= InheritanceModel_Company; Trusted_Connection = true; TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<FullTimeEmployee>()
            //    .HasBaseType<Employee>();

            //modelBuilder.Entity<PartTimeEmployee>()
            //    .HasBaseType<Employee>();

            //modelBuilder.Entity<Employee>()
            //    .HasDiscriminator<string>("EmployeeType")
            //    .HasValue<FullTimeEmployee>("FTE")
            //    .HasValue<PartTimeEmployee>("PTE");

            modelBuilder.Entity<FullTimeEmployee>()
                .ToTable("FullTimeEmployees");

            modelBuilder.Entity<PartTimeEmployee>()
                .ToTable("PartTimeEmployees");
        }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }
    }
}
