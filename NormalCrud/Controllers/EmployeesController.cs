using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NormalCrud.Data;
using NormalCrud.DTOs;
using NormalCrud.Models;
using static NormalCrud.DTOs.RelationshipDtos;

namespace NormalCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Employees
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _context.Employees
                .Select(e => new RelationshipDtos.EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,

                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.Name,

                    Profile = e.EmployeeProfile == null ? null :
                        new EmployeeProfileDto
                        {
                            Id = e.EmployeeProfile.Id,
                            Phone = e.EmployeeProfile.Phone,
                            Address = e.EmployeeProfile.Address,
                            DateOfBirth = e.EmployeeProfile.DateOfBirth
                        },

                    Projects = e.EmployeeProjects.Select(ep =>
                        new EmployeeProjectDto
                        {
                            EmployeeId = ep.EmployeeId,
                            EmployeeName = e.Name,
                            ProjectId = ep.ProjectId,
                            ProjectName = ep.Project.Name,
                            AssignedOn = ep.AssignedOn
                        }).ToList()
                })
                .ToListAsync();

            return Ok(employees);
        }

        // GET: api/Employees/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _context.Employees
                .Where(e => e.Id == id)
                .Select(e => new RelationshipDtos.EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,

                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.Name,

                    Profile = e.EmployeeProfile == null ? null :
                        new EmployeeProfileDto
                        {
                            Id = e.EmployeeProfile.Id,
                            Phone = e.EmployeeProfile.Phone,
                            Address = e.EmployeeProfile.Address,
                            DateOfBirth = e.EmployeeProfile.DateOfBirth
                        },

                    Projects = e.EmployeeProjects.Select(ep =>
                        new EmployeeProjectDto
                        {
                            EmployeeId = ep.EmployeeId,
                            EmployeeName = e.Name,
                            ProjectId = ep.ProjectId,
                            ProjectName = ep.Project.Name,
                            AssignedOn = ep.AssignedOn
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // POST: api/Employees
        [HttpPost]
        public async Task<IActionResult> Create(RelationshipDtos.CreateEmployeeDto request)
        {
            var department = await _context.Departments
                .FindAsync(request.DepartmentId);

            if (department == null)
                return BadRequest("Invalid DepartmentId");

            var employee = new Employee
            {
                Name = request.Name,
                Email = request.Email,
                Salary = request.Salary,
                DepartmentId = request.DepartmentId
            };

            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                new
                {
                    employee.Id,
                    employee.Name,
                    employee.Email,
                    employee.Salary,
                    employee.DepartmentId
                });
        }

        // PUT: api/Employees/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            RelationshipDtos.UpdateEmployeeDto request)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            var department = await _context.Departments
                .AnyAsync(d => d.Id == request.DepartmentId);

            if (!department)
                return BadRequest("Invalid DepartmentId");

            employee.Name = request.Name;
            employee.Email = request.Email;
            employee.Salary = request.Salary;
            employee.DepartmentId = request.DepartmentId;

            await _context.SaveChangesAsync();

            return Ok("Employee updated successfully");
        }

        // DELETE: api/Employees/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return Ok("Employee deleted successfully");
        }


        // =========================================
        // ONE TO ONE - EMPLOYEE PROFILE CRUD
        // =========================================

        // POST: api/Employees/1/profile
        [HttpPost("{id}/profile")]
        public async Task<IActionResult> CreateProfile(
            int id,
            CreateEmployeeProfileDto request)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            var existingProfile = await _context.EmployeeProfiles
                .AnyAsync(p => p.EmployeeId == id);

            if (existingProfile)
                return BadRequest("Employee profile already exists");

            var profile = new EmployeeProfile
            {
                EmployeeId = id,
                Phone = request.Phone,
                Address = request.Address,
                DateOfBirth = request.DateOfBirth
            };

            _context.EmployeeProfiles.Add(profile);

            await _context.SaveChangesAsync();

            return Ok(new EmployeeProfileDto
            {
                Id = profile.Id,
                Phone = profile.Phone,
                Address = profile.Address,
                DateOfBirth = profile.DateOfBirth
            });
        }

        // GET: api/Employees/1/profile
        [HttpGet("{id}/profile")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var profile = await _context.EmployeeProfiles
                .Where(p => p.EmployeeId == id)
                .Select(p => new EmployeeProfileDto
                {
                    Id = p.Id,
                    Phone = p.Phone,
                    Address = p.Address,
                    DateOfBirth = p.DateOfBirth
                })
                .FirstOrDefaultAsync();

            if (profile == null)
                return NotFound("Profile not found");

            return Ok(profile);
        }

        // PUT: api/Employees/1/profile
        [HttpPut("{id}/profile")]
        public async Task<IActionResult> UpdateProfile(
            int id,
            UpdateEmployeeProfileDto request)
        {
            var profile = await _context.EmployeeProfiles
                .FirstOrDefaultAsync(p => p.EmployeeId == id);

            if (profile == null)
                return NotFound("Profile not found");

            profile.Phone = request.Phone;
            profile.Address = request.Address;
            profile.DateOfBirth = request.DateOfBirth;

            await _context.SaveChangesAsync();

            return Ok("Profile updated successfully");
        }

        // DELETE: api/Employees/1/profile
        [HttpDelete("{id}/profile")]
        public async Task<IActionResult> DeleteProfile(int id)
        {
            var profile = await _context.EmployeeProfiles
                .FirstOrDefaultAsync(p => p.EmployeeId == id);

            if (profile == null)
                return NotFound("Profile not found");

            _context.EmployeeProfiles.Remove(profile);

            await _context.SaveChangesAsync();

            return Ok("Profile deleted successfully");
        }
    }
}