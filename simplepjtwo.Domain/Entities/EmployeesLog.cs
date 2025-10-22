using System;
using System.ComponentModel.DataAnnotations;

namespace simplepjtwo.Domain.Entities
{
    public class EmployeesLog
    {
        [Key]
        public int EmployeeId { get; set; }
        public DateTime TDate { get; set; }
        public char TType { get; set; }
        public string TUser { get; set; }
    }
}