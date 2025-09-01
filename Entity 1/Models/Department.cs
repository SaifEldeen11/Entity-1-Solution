using Entity_1.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1
{
    // Model
    internal class Department
    {
        public int DeptId { get; set; }
        public string DepartmentName { get; set; }

        public int? Code { get; set; }
        public DateTime? DateOfCreation { get; set; }

        // navigational prop [One]
        // EF core : Department must has one and only one to mange it [Total]
        //public List<Employee> Manager { get; set; } many 
        public Employee? Manager { get; set; } // not null total 
        //[ForeignKey(nameof(Manager))]
        public int? ManagerEmpId { get; set; }

        // navigational prop [Many]

        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>(); // To Ensure the uniqness of data :) and it is beter with big data
    }
}
