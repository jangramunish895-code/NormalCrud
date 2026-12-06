namespace NormalCrud.Models
{
    public class Employee
    {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
  
    public decimal Salary { get; set; }
    public int DepartmentId { get; set; }
        public Department? Department { get; set; } = null;
        public EmployeeProfile? EmployeeProfile { get; set; }

        public ICollection<EmployeeProject> EmployeeProjects { get; set; }
        = new List<EmployeeProject>();
    }
}
