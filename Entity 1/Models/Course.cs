using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_1.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public  string Title { get; set; }

        public ICollection<Student_Course> CourseStudents { get; set; }= new HashSet<Student_Course>();
    }
}
