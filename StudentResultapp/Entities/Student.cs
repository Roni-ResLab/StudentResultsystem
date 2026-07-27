using System.ComponentModel.DataAnnotations;

namespace StudentResultapp.Entities
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public double? TotalMarks { get; set; }
        public double? AverageMarks { get; set; }
        public Char? Grade { get; set; }
        public int DepartmentId { get; set; }
        public Depertment Department { get; set; }
    }
}
