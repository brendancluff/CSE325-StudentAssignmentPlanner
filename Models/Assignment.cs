namespace StudentAssignmentPlanner.Models;

public class Assignment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; } = DateTime.Today;
    public bool IsCompleted { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
}
