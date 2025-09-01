using Entity_1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1.Configration
{
    internal class EmployeeConfigrations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Age).
                IsRequired();
            builder.HasOne(E => E.ManagedDepartment).
                WithOne(D => D.Manager).
                HasForeignKey<Department>(D => D.ManagerEmpId).
                OnDelete(DeleteBehavior.NoAction);
                //IsRequired();
            // owns , owned entityu/
            builder.OwnsOne(E => E.EmpAdress,Adress =>Adress.WithOwner());

            builder.HasOne(e => e.EmployeeDepartment)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentDeptId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
