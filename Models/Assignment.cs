using System.ComponentModel.DataAnnotations;

namespace StudentAssignmentPlanner.Models;

public class Assignment
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime DueDate { get; set; } = DateTime.Today;

    public bool IsCompleted { get; set; }

    public int CourseId { get; set; }

    public Course? Course { get; set; }

    public string UserId { get; set; } = string.Empty;
}