using System.ComponentModel.DataAnnotations;

namespace simplepjtwo.Domain.Entities
{
    public class Student
    {
        [Key]
        public int Admno { get; set; }
        public string Name { get; set; }
        public string Marks { get; set; } // Assuming marks_array is a string representation
    }
}