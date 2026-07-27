using System.ComponentModel.DataAnnotations;

namespace StudentResultapp.Entities
{
    public class Result
    {
        [Key]
        public int ResultId { get; set; }
        public string subject { get; set; }
        public double Marks { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}
