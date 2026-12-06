namespace NormalCrud.DTOs
{
    public class RelationshipDtos
    {
  
        // Department DTOs
        public class CreateDepartmentDto
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }

        public class UpdateDepartmentDto
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }

        public class DepartmentDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int EmployeeCount { get; set; }
        }


        // Employee DTOs
        public class CreateEmployeeDto
        {
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public decimal Salary { get; set; }
            public int DepartmentId { get; set; }
        }

        public class UpdateEmployeeDto
        {
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public decimal Salary { get; set; }
            public int DepartmentId { get; set; }
        }

        public class EmployeeDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public decimal Salary { get; set; }

            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; } = string.Empty;

            public EmployeeProfileDto? Profile { get; set; }

            public List<EmployeeProjectDto> Projects { get; set; } = new();
        }


        // Employee Profile DTOs
        public class CreateEmployeeProfileDto
        {
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }
        }

        public class UpdateEmployeeProfileDto
        {
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }
        }

        public class EmployeeProfileDto
        {
            public int Id { get; set; }
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }
        }


        // Project DTOs
        public class CreateProjectDto
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }

        public class UpdateProjectDto
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }

        public class ProjectDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;

            public List<EmployeeProjectDto> Employees { get; set; } = new();
        }

        public class EmployeeProjectDto
        {
            public int EmployeeId { get; set; }
            public string EmployeeName { get; set; } = string.Empty;
            public int ProjectId { get; set; }
            public string ProjectName { get; set; } = string.Empty;
            public DateTime AssignedOn { get; set; }
        }
    }
}

