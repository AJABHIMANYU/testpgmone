namespace simplepjtwo.Application.DTOs
{
    public class SalaryHistoryDto
    {
        public int EmployeeId { get; set; }
        public decimal OldSalary { get; set; }
        public decimal NewSalary { get; set; }
        public DateTime Changed { get; set; }
    }
}