using System.ComponentModel.DataAnnotations;

namespace StudentResultapp.Models
{
    public class DepertmentViewModel
    {
        [Key]
        public int DepertmentId { get; set; }
        public string DepertmentName { get; set; }
        public string DepertmentHead { get; set; }
    }
}
