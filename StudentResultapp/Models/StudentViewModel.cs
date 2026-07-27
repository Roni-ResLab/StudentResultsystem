using System.ComponentModel.DataAnnotations;

namespace StudentResultapp.Models
{
    public class StudentViewModel
    {
        [Key]

        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int DepartmentId { get; set; }
    }
}
