namespace StudentDataService.Models;

public class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public List<StudentModel> Students { get; set; } = new();
}