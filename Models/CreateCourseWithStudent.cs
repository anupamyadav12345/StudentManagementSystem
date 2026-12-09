namespace StudentDataService.Models;

public class CreateCourseWithStudentsModel
{
    public string CourseName { get; set; } = string.Empty;

    public List<StudentModel> Students { get; set; } = new();
}