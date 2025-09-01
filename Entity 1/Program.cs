// This Code was made by Eng Saif :)
using Entity_1.Contexts;
using Entity_1.InheritanceModels;
using Entity_1.Migrations;
using Entity_1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Data;

namespace Entity_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // So here all the demo the rest was database first and all was physical implemntation
            // here is all the code i hope it is good thanks for ur time :)
            #region Joins
            // Matching records form two records
            //using CompanyDbContext context = new CompanyDbContext();
            #region InnerJoin

            #region Query
            //var result = from d in context.Set<Department>()
            //             join e in context.Employees
            //             on d.DeptId equals e.DepartmentDeptId
            //             select new {
            //             EmpId = e.Id,
            //             EmpName=e.Name,
            //             EmpDept=e.DepartmentDeptId,
            //             deptname=d.DepartmentName
            //             }; 
            #endregion

            #region Fluent
            // first table => second table in join,on from outer , inner, output shape 

            //var result = context.Set<Department>().Join(context.Employees,
            //                                           d => d.DeptId,
            //                                           e => e.DepartmentDeptId,
            //                                           (d, e) => new
            //                                           {
            //                                               EmpId = e.Id,
            //                                               EmpName = e.Name,
            //                                               EmpDept = e.DepartmentDeptId,
            //                                               deptname = d.DepartmentName

            //                                           }
            //                                           ); 
            #endregion



            #endregion

            #region GroupJoin
            //var result = context.Set<Department>().GroupJoin(context.Employees,
            //                                                d => d.DeptId,
            //                                                e => e.DepartmentDeptId,
            //                                                (d, Employees) => new
            //                                                {
            //                                                    Department = d,
            //                                                    Employees
            //                                                }
            //                                                );

            //var result = from d in context.Set<Department>()
            //             join e in context.Employees
            //             on d.DeptId equals e.DepartmentDeptId
            //             into emps
            //             select new
            //             {
            //                 Department = d,
            //                 Employees = emps

            //             };
            //var result2 = from e in context.Employees
            //             join d in context.Set<Department>()
            //             on e.DepartmentDeptId equals d.DeptId
            //             into emps
            //             select new   
            //             {
            //                 Department = emps,
            //                 Employees = e

            //             }; 
            #endregion

            #region Cross Join 
            //var result = context.Employees.Select(e => context.Set<Department>().Select(d => new
            //{
            //    Employee = e.Name,
            //    Department = d.DepartmentName,



            //})).ToList();


            //var result = from e in context.Employees
            //             from d in context.Set<Department>()
            //             select new
            //             {
            //                 Employee = e.Name,
            //                 Department = d.DepartmentName
            //             };

            //foreach (var e in result)
            //{
            //    Console.WriteLine(e);
            //}
            //foreach (var e in result)
            //{
            //    //Console.WriteLine(e);
            //    foreach (var item in e)
            //    {
            //        //Console.WriteLine(item.Employee);
            //        Console.Write($" {item.Employee}-----");
            //        Console.WriteLine(item.Department);
            //    }
            //}
            //Console.WriteLine(e); 
            #endregion
            #endregion

            #region Mapping Inheritance
            //FullTimeEmployee FTE = new FullTimeEmployee()
            //{
            //    //Id = 1,
            //    Name = "saif",
            //    Age = 16,
            //    Adress = "cairo",
            //    Salary = 1_0000,
            //    StartDate = new DateOnly(2024, 2, 14)

            //};
            //PartTimeEmployee PTE = new PartTimeEmployee()
            //{
            //    //Id = 2,
            //    Name = "hamada",
            //    Age = 16,
            //    Adress = "cairo",
            //    CountOfHours = 24,
            //    HourRate = 100

            //};
            //using InheritanceDbContext context = new InheritanceDbContext();
            //context.Employees.Add(FTE);
            //context.Employees.Add(PTE);
            //context.SaveChanges();

            //var result = context.Employees.Select(e => e);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Name}");
            //}

            //foreach (var Emp in result.OfType<FullTimeEmployee>())
            //{
            //    Console.WriteLine($"EmployeeName:{Emp.Name} :: Id:{Emp.Id}");
            //}
            //Console.WriteLine("----------------------");
            //foreach (var Emp in result.OfType<PartTimeEmployee>())
            //{
            //    Console.WriteLine($"EmployeeName:{Emp.Name} :: Id:{Emp.Id}");
            //} 
            #endregion
            //using InheritanceDbContext context = new InheritanceDbContext();

            #region Local KeyWord
            #region Example 1
            //var result = context.Employees.Local.Any(e => e.Age is not null);
            //Console.WriteLine(result);
            //result = context.Employees.Any(e => e.Age != null);
            //Console.WriteLine(result); 
            #endregion

            #region Example 2 
            //var emp1 = context.Employees.FirstOrDefault();
            //if (emp1 != null)
            //{
            //   Console.WriteLine(emp1.Name,emp1.Age);
            //    emp1.Age = null;
            //}
            //var result = context.Employees.Local.Any(e => e.Age is not null);
            //Console.WriteLine(result); 
            #endregion 
            #endregion




        }




    }
}
