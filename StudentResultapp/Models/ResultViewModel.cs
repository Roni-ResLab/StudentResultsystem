using System.ComponentModel.DataAnnotations;

namespace StudentResultapp.Models
{
    public class ResultViewModel

    {
        [Key]
        public int ResultId { get; set; }
        public string Subject { get; set; }
        public double Marks { get; set; }
        public int StudentId { get; set; }
    }
}
