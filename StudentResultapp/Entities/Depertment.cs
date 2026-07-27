using System.ComponentModel.DataAnnotations;

namespace StudentResultapp.Entities
{
    public class Depertment
    {
        [Key]
        public int  DepertmentId { get; set; }
        public string DepertmentName { get; set; }
        public string DepertmentHead { get; set; }
    
    }
}
