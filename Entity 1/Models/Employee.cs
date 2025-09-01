using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1.Models
{
    // Model: POCO Class  [Plain Old in CLR object ] , Domain Model , Entity
    [Table("Employees",Schema ="dbo"),]
    internal class Employee
    {
        #region By Convension
        // Public Numeric Property named as Id , [ Employee Id ]
        // Automaticly Assumed To Be Primary Key of Table with idntity constrain 1 and increament with 1 (1,1) 
        public int Id { get; set; } // PK with identity (1,1)

        // Allow Null , nvarchar(max)
        // coloum allows null nvarchar(max)
        public string? Name { get; set; }

        // does't allow null , decimal(18,2) 
        public decimal Salary { get; set; }

        // does't allow null , int
        public int Age { get; set; }
        // Navigional prop
        // EFC: may manage one dept if "?"
        [InverseProperty(nameof(Department.Manager))]
        public Department? ManagedDepartment { get; set; }

        public Adress EmpAdress { get; set; }


        [ForeignKey(nameof(EmployeeDepartment))]
        public int DepartmentDeptId { get; set; }
        [InverseProperty(nameof(Department.Employees))]
        public Department EmployeeDepartment { get; set; }
        #endregion

        #region Data Anotaions
        //[Key] // PK
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)] // 1 => 1++ [IdetityConstrains]
        ////[DatabaseGenerated(DatabaseGeneratedOption.None)] // None
        ////[DatabaseGenerated(DatabaseGeneratedOption.Computed)] // DB will insert mvalue when inserting or updating
        //public int EmpId { get; set; } // PK
        //[Column("EmpName", TypeName = "varchar")]
        //[MaxLength(50, ErrorMessage = "Error:Max Length is 50")]
        //[MinLength(3, ErrorMessage = "Error:Name Can't be less than 3 chars")]
        //[Length(3, 50, ErrorMessage = "Name must be more than 3 chars and less than 50 chars ")]
        //[StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be more than 3 chars and less than 50 chars ")]
        //public string? EmpName { get; set; }


        //[Column(TypeName = "money")]
        //[DataType(DataType.Currency)]
        //public double Salary { get; set; }


        //[Range(18, 60, ErrorMessage = "Employee must be at least 18 and less than 60")]

        ////[AllowedValues(18,19,20,21,22)]
        ////[DeniedValues(15,16,17,13,14)]
        //public int? Age { get; set; }


        //[Phone]
        //[DataType(DataType.PhoneNumber)]
        //public string? PhoneNumber { get; set; }
        //[DataType(DataType.Password)]
        //public string? Password { get; set; }

        //[EmailAddress]
        //[DataType(DataType.EmailAddress)]
        //public string Email { get; set; }


        //[NotMapped]
        //public int test { get; set; }
        #endregion





    }
}
