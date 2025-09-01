using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1.Configration
{
    internal class DepartmentConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(D => D.DateOfCreation)
                   .IsRequired(false);
                    //.HasComputedColumnSql("GetDate()");
            builder.Property<string>(D => D.DepartmentName)
            .IsRequired()
            .HasColumnName("Name")
            .HasColumnType("varchar").HasMaxLength(50)
            .HasDefaultValue("Software Engineering");
            builder.HasKey(D => D.DeptId);
            builder.ToTable("Department");

            builder.HasOne(D => D.Manager).
                WithOne(E => E.ManagedDepartment)
                .HasForeignKey<Department>(D => D.ManagerEmpId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();


            //builder.HasMany(d => d.Employees)
            //    .WithOne(e => e.EmployeeDepartment)
            //    .HasForeignKey(e => e.DepartmentDeptId)
            //    .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
