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
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Projects
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _context.Projects
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,

                    Employees = p.EmployeeProjects.Select(ep =>
                        new EmployeeProjectDto
                        {
                            EmployeeId = ep.EmployeeId,
                            EmployeeName = ep.Employee.Name,
                            ProjectId = ep.ProjectId,
                            ProjectName = p.Name,
                            AssignedOn = ep.AssignedOn
                        }).ToList()
                })
                .ToListAsync();

            return Ok(projects);
        }

        // GET: api/Projects/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _context.Projects
                .Where(p => p.Id == id)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,

                    Employees = p.EmployeeProjects.Select(ep =>
                        new EmployeeProjectDto
                        {
                            EmployeeId = ep.EmployeeId,
                            EmployeeName = ep.Employee.Name,
                            ProjectId = ep.ProjectId,
                            ProjectName = p.Name,
                            AssignedOn = ep.AssignedOn
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            if (project == null)
                return NotFound("Project not found");

            return Ok(project);
        }

        // POST: api/Projects
        [HttpPost]
        public async Task<IActionResult> Create(CreateProjectDto request)
        {
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description
            };

            _context.Projects.Add(project);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = project.Id },
                new ProjectDto
                {
                    Id = project.Id,
                    Name = project.Name,
                    Description = project.Description
                });
        }

        // PUT: api/Projects/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateProjectDto request)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return NotFound("Project not found");

            project.Name = request.Name;
            project.Description = request.Description;

            await _context.SaveChangesAsync();

            return Ok("Project updated successfully");
        }

        // DELETE: api/Projects/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return NotFound("Project not found");

            _context.Projects.Remove(project);

            await _context.SaveChangesAsync();

            return Ok("Project deleted successfully");
        }


        // =========================================
        // MANY TO MANY - ASSIGN EMPLOYEE
        // =========================================

        // POST: api/Projects/1/employees/2
        [HttpPost("{projectId}/employees/{employeeId}")]
        public async Task<IActionResult> AssignEmployee(
            int projectId,
            int employeeId)
        {
            var projectExists = await _context.Projects
                .AnyAsync(p => p.Id == projectId);

            if (!projectExists)
                return NotFound("Project not found");

            var employeeExists = await _context.Employees
                .AnyAsync(e => e.Id == employeeId);

            if (!employeeExists)
                return NotFound("Employee not found");

            var alreadyAssigned = await _context.EmployeeProjects
                .AnyAsync(ep =>
                    ep.ProjectId == projectId &&
                    ep.EmployeeId == employeeId);

            if (alreadyAssigned)
                return BadRequest("Employee already assigned to this project");

            var employeeProject = new EmployeeProject
            {
                EmployeeId = employeeId,
                ProjectId = projectId,
                AssignedOn = DateTime.UtcNow
            };

            _context.EmployeeProjects.Add(employeeProject);

            await _context.SaveChangesAsync();

            return Ok("Employee assigned to project successfully");
        }


        // DELETE: api/Projects/1/employees/2
        [HttpDelete("{projectId}/employees/{employeeId}")]
        public async Task<IActionResult> RemoveEmployee(
            int projectId,
            int employeeId)
        {
            var employeeProject = await _context.EmployeeProjects
                .FirstOrDefaultAsync(ep =>
                    ep.ProjectId == projectId &&
                    ep.EmployeeId == employeeId);

            if (employeeProject == null)
                return NotFound("Employee assignment not found");

            _context.EmployeeProjects.Remove(employeeProject);

            await _context.SaveChangesAsync();

            return Ok("Employee removed from project successfully");
        }
    }
}