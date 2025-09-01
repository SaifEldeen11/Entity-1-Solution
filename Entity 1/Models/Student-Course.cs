using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1.Models
{
    [PrimaryKey(nameof(StId),nameof(CrsId))]
    internal class Student_Course
    {
        //[ForeignKey(nameof(Student))]
        public int StId { get; set; }
        //[ForeignKey(nameof(Course))]
        public int CrsId { get; set; }
        public int Grade { get; set; }

        public Student student { get; set; }
        public Course course { get; set; }


    }
}
