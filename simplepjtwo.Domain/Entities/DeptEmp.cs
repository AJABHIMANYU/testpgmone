using System.ComponentModel.DataAnnotations;

namespace simplepjtwo.Domain.Entities
{
    public class DeptEmp
    {
        [Key]
        public string DepartmentName { get; set; }
        public string Employees { get; set; }
    }
}