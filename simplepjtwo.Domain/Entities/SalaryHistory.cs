using System;
using System.ComponentModel.DataAnnotations;

namespace simplepjtwo.Domain.Entities
{
    public class SalaryHistory
    {
        [Key]
        public int EmployeeId { get; set; }
        public decimal OldSalary { get; set; }
        public decimal NewSalary { get; set; }
        public DateTime Changed { get; set; }
    }
}