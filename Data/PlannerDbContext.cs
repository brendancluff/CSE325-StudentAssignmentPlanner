using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentAssignmentPlanner.Models;

namespace StudentAssignmentPlanner.Data;

public class PlannerDbContext : IdentityDbContext<IdentityUser>
{
    public PlannerDbContext(
        DbContextOptions<PlannerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Assignment> Assignments { get; set; }
}