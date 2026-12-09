
using System.Data;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using StudentDataService.Models;
using StudentDataService.Services;

namespace StudentDataService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{

    private readonly StudentService _studentService;

    public StudentsController(StudentService _studentService)
    {
        this._studentService = _studentService;
    }
    [HttpGet]
    public IActionResult GetStudents()
    {
        return Ok(_studentService.getAllStudents());
    }

    [HttpPost]
    public IActionResult addStudent([FromBody] StudentModel student)
    {
        try
        {
            int studentId = this._studentService.addStudent(student);
            return StatusCode(201, new
            {
                StudentId = studentId,
                message = "The Student got inserted",
            });
        }
        catch (ArgumentException e)
        {
            return StatusCode(404, new
            {
                message = "The CourseId is not valid",
            });
        }
    }

    [HttpPut]
    public IActionResult updateStudentById([FromBody] StudentModel studentModel)
    {
        try
        {
            this._studentService.updateStudentById(studentModel);
            return StatusCode(201, new
            {
                message = "The student got updated",
                Student = studentModel
            });
        }
        catch (Exception e)
        {
            return StatusCode(404, new
            {
                Message = e.Message
            });
        }
    }

    [HttpDelete]
    public IActionResult deleteStudent([FromQuery] int studentId)
    {
        try
        {
            _studentService.deleteStudent(studentId);
            return StatusCode(200, new
            {
                messag = "The Student got deleted",
                StudentId = studentId,
            });
        }
        catch (Exception e)
        {
            return StatusCode(404, new
            {
                message = e.Message,
            });
        }
    }

    [HttpGet("Disconnected")]
    public IActionResult GetStudentsDisconnected()
    {
        DataSet dataSet = _studentService.GetStudentDisconnected();
        DataTable table = dataSet.Tables["Students"]!;

        var students = table.AsEnumerable().Select(row => new
        {
            StudentId = row.Field<int>("StudentId"),
            Name = row.Field<string>("Name"),
            RollNo = row.Field<string>("RollNo"),
            CourseId = row.Field<int>("CourseId"),
            CourseName = row.Field<string>("CourseName")
        }).ToList();

        return StatusCode(200, students);
    }

    [HttpPost("StudentsWithCourse")]
    public IActionResult CreateStudentWithCourseId([FromBody] CreateCourseWithStudentsModel model)
    {
        try
        {
            _studentService.insertAllstudentsViaCourseModel(model);
            return StatusCode(201, new
            {
                message = "The Students got created"
            });
        }
        catch (Exception e)
        {
            return StatusCode(400, new
            {
                message = e.Message
            });
        }
    }

    [HttpGet("{studentId:int}")]
    public IActionResult getStudentId([FromRoute] int studentId)
    {
        var student = _studentService.getStudentById(studentId);

        if (student == null)
            return StatusCode(404, new { message = "Student not found." });

        return StatusCode(200, student);
    }


}
