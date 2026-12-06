namespace NormalCrud.Models
{
    public class EmployeeProfile
    {
        public int Id { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        // Foreign Key
        public int EmployeeId { get; set; }

        public Employee Employee { get; set; } = null!;
    }
}
