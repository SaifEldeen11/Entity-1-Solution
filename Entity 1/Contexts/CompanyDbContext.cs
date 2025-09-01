using Entity_1.Configration;
using Entity_1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1.Contexts
{
    // Now my class is DbContext class :)
    internal class CompanyDbContext : DbContext
    {
        // by defult will happen 
        //public CompanyDbContext():base()
        //{
        //}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder); // base fady aslaa habibi sba77 elfol

            // 1. Connection String 3nowan database
            // 1. Data Source 
            optionsBuilder.UseSqlServer("Server=.; Database= Sefo'sCompany; Trusted_Connection = true; TrustServerCertificate=true");
        }
        // Fluent APIs here
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new EmployeeConfigrations());
            //modelBuilder.ApplyConfiguration(new DepartmentConfigrations());


            // Apply all configrations from all class that implements that implement IEntityTypeConfiguration
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            //modelBuilder.Entity<Student>()
            //.HasMany(s => s.StudentCourses)
            //.WithMany(c => c.CourseStudents)
            //.UsingEntity(sc => sc.ToTable("StudentCourse"));
            modelBuilder.Entity<Student_Course>()
            .HasKey(cs => new { cs.StId, cs.CrsId });

            modelBuilder.Entity<Student_Course>()
                .HasOne(SC => SC.student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StId);

            modelBuilder.Entity<Course>()
                .HasMany(c => c.CourseStudents)
                .WithOne(sc => sc.course)
                .HasForeignKey(sc => sc.CrsId);


            modelBuilder.Entity<Department>()
                .HasData(
                new Department() { DeptId=1,DepartmentName = "SoftWareEngineering", Code = 116, DateOfCreation = new DateTime(2021, 11, 13) },
                new Department() {DeptId=2,DepartmentName = "Marketing", Code = 69, DateOfCreation = new DateTime(2023, 11, 13) }
                    

                );


            #region 1
            //base.OnModelCreating(modelBuilder);
            //modelBuilder.Entity<Department>()
            //    .ToTable("Department");

            ////modelBuilder.Entity<Department>().HasKey("DeptId");
            //modelBuilder.Entity<Department>().HasKey(D => D.DeptId);
            //modelBuilder.Entity<Department>().HasKey(D => new { D.DeptId, D.Code });

            //modelBuilder.Entity<Department>().Property("DepartmentName").IsRequired(); //IsRequired(false)
            //modelBuilder.Entity<Department>().Property<string>(D => D.DepartmentName)
            //    .IsRequired()
            //    .HasColumnName("Name")
            //    .HasColumnType("varchar").HasMaxLength(50)
            //    .HasDefaultValue("Software Engineering");


            //modelBuilder.Entity<Department>().Property(D => D.DateOfCreation)
            //    .IsRequired(false)
            //    //.HasDefaultValue(DateTime.Now)
            //    .HasComputedColumnSql("GetDate()");

            modelBuilder.Entity<Department>(build =>
            {
                //build.Property(D => D.DateOfCreation)
                //.IsRequired(false)
                ////.HasDefaultValue(DateTime.Now)
                //.HasComputedColumnSql("GetDate()");
                //build.Property<string>(D => D.DepartmentName)
                //.IsRequired()
                //.HasColumnName("Name")
                //.HasColumnType("varchar").HasMaxLength(50)
                //.HasDefaultValue("Software Engineering");
                //build.HasKey(D => D.DeptId);
                //build.ToTable("Department");
            }
            );
            //modelBuilder.Entity<Employee>().Property(E => E.Age).IsRequired(); 
            #endregion
        }
        public DbSet<Employee> Employees { get; set; } // A MUST
        //public DbSet<Department> Departments { get; set; }
        //public DbSet<Product> Products { get; set; }
        //public DbSet<Project> Projects { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
    }
}
