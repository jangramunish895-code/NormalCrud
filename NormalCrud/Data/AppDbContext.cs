using Microsoft.EntityFrameworkCore;
using NormalCrud.Models;

namespace NormalCrud.Data
{
    public class AppDbContext:DbContext
    {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<EmployeeProfile> EmployeeProfiles { get; set; }

        public DbSet<Project> Projects { get; set; }

        public DbSet<EmployeeProject> EmployeeProjects { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>().HasMany(d => d.Employees).
            WithOne(e => e.Department).
            HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
       .HasOne(e => e.EmployeeProfile)
       .WithOne(p => p.Employee)
       .HasForeignKey<EmployeeProfile>(p => p.EmployeeId)
       .OnDelete(DeleteBehavior.Cascade);


            // Many-to-Many Primary Key
            modelBuilder.Entity<EmployeeProject>()
                .HasKey(ep => new { ep.EmployeeId, ep.ProjectId });


            // Employee Relationship
            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId);


            // Project Relationship
            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId);
        }
    }
}
