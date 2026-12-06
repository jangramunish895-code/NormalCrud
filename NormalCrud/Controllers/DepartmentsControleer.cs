using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NormalCrud.Data;
using Microsoft.EntityFrameworkCore;
using static NormalCrud.DTOs.RelationshipDtos;
using NormalCrud.Models;


namespace NormalCrud.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class DepartmentsController : ControllerBase
        {
            private readonly AppDbContext _context;

            public DepartmentsController(AppDbContext context)
            {
                _context = context;
            }

            // GET: api/Departments
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var departments = await _context.Departments
                    .Select(d => new DepartmentDto
                    {
                        Id = d.Id,
                        Name = d.Name,
                        Description = d.Description,
                        EmployeeCount = d.Employees.Count()
                    })
                    .ToListAsync();

                return Ok(departments);
            }

            // GET: api/Departments/1
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var department = await _context.Departments
                    .Where(d => d.Id == id)
                    .Select(d => new DepartmentDto
                    {
                        Id = d.Id,
                        Name = d.Name,
                        Description = d.Description,
                        EmployeeCount = d.Employees.Count()
                    })
                    .FirstOrDefaultAsync();

                if (department == null)
                    return NotFound("Department not found");

                return Ok(department);
            }

            // POST: api/Departments
            [HttpPost]
            public async Task<IActionResult> Create(CreateDepartmentDto request)
            {
                var department = new Department
                {
                    Name = request.Name,
                    Description = request.Description
                };

                _context.Departments.Add(department);

                await _context.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = department.Id },
                    new DepartmentDto
                    {
                        Id = department.Id,
                        Name = department.Name,
                        Description = department.Description,
                        EmployeeCount = 0
                    });
            }

            // PUT: api/Departments/1
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(
                int id,
                UpdateDepartmentDto request)
            {
                var department = await _context.Departments.FindAsync(id);

                if (department == null)
                    return NotFound("Department not found");

                department.Name = request.Name;
                department.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("Department updated successfully");
            }

            // DELETE: api/Departments/1
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var department = await _context.Departments.FindAsync(id);

                if (department == null)
                    return NotFound("Department not found");

                // Employees exist to FK delete restriction prevent karega.
                if (await _context.Employees.AnyAsync(e => e.DepartmentId == id))
                    return BadRequest("Cannot delete department having employees");

                _context.Departments.Remove(department);

                await _context.SaveChangesAsync();

                return Ok("Department deleted successfully");
            }
        }
    }
}
