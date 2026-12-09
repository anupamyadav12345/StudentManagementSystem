using System.ComponentModel.DataAnnotations;

namespace StudentDataService.Models;

public class StudentModel
{
    public int StudentId { get; set; }

    [Required(ErrorMessage = "student name is required")]
    [StringLength(maximumLength: 100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;


    [Required(ErrorMessage = "Student rollno is required")]
    [StringLength(20, MinimumLength = 2)]
    public string RollNo { get; set; } = string.Empty;


    public int CourseId { get; set; }

    public Course? Course { get; set; }
}