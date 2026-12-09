using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using StudentDataService.Models;
using StudentDataService.Repositories;

namespace StudentDataService.Services;

public class StudentService
{
    private readonly StudentRepository _studentRepository;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;

    public StudentService(StudentRepository studentRepository, IMemoryCache memoryCache, IConfiguration configuration)
    {
        this._studentRepository = studentRepository;
        this._cache = memoryCache;
        this._configuration = configuration;
    }

    public string GetMessage()
    {
        return "Hello! This message comes from StudentService.";
    }

    public List<StudentModel> getAllStudents()
    {
        const string cacheKey = "students_all";

        //Check whether students are already cached
        if (_cache.TryGetValue(
            cacheKey, out List<StudentModel>? cachedStudents))
        {
            return cachedStudents!;
        }

        // Cache miss: retrieve students from database
        List<StudentModel> students =
            _studentRepository.GetAllStudents();

        //Read expiration duration from appsettings.json
        int minutes = _configuration.GetValue<int>(
            "Caching:StudentCacheDurationMinutes", 5);

        //Store students in cache
        var options = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(minutes));

        _cache.Set(cacheKey, students, options);

        return students;
    }

    public int addStudent(StudentModel student)
    {
        bool isCountExists =
            _studentRepository.courseExists(student.CourseId);

        if (!isCountExists)
            throw new ArgumentException("Your courseId is not Valid");

        int studentId = _studentRepository.addStudent(student);

        _cache.Remove("students_all");

        return studentId;
    }

    public bool updateStudentById(StudentModel studentModel)
    {

        bool isexist = _studentRepository.courseExists(studentModel.CourseId);
        if (!isexist)
        {
            throw new ArgumentException("Your courseId does not exists Please give a valid courseId");
        }
        isexist = _studentRepository.UpdateStudentbyId(studentModel);

        if (!isexist)
        {
            throw new ArgumentException("Your student does not exist");
        }
        _cache.Remove("students_all");
        _cache.Remove($"student_{studentModel.StudentId}");

        return isexist;
    }

    public bool deleteStudent(int studentId)
    {
        bool isexist = _studentRepository.deleteStudent(studentId);

        if (!isexist)
        {
            throw new ArgumentException("The studentId was not found");
        }

        _cache.Remove("students_all");
        _cache.Remove($"student_{studentId}");


        return isexist;
    }

    public DataSet GetStudentDisconnected()
    {
        return _studentRepository.getStudentsDisconnected();
    }

    public int insertAllstudentsViaCourseModel(CreateCourseWithStudentsModel model)
    {
        if (string.IsNullOrWhiteSpace(model.CourseName))
        {
            throw new ArgumentException("Course name is required.");
        }

        // Validate Students
        if (model.Students == null || model.Students.Count == 0)
        {
            throw new ArgumentException("At least one student is required.");
        }

        foreach (StudentModel student in model.Students)
        {
            if (string.IsNullOrWhiteSpace(student.Name))
                throw new ArgumentException("Student name is required.");

            if (string.IsNullOrWhiteSpace(student.RollNo))
                throw new ArgumentException("Student roll number is required.");
        }
        int courseId = _studentRepository.CreateCourseWithStudents(model);

        _cache.Remove("students_all");

        // Call repository
        return courseId;
    }

    public StudentModel? getStudentById(int studentId)
    {
       string cacheKey = $"student_{studentId}";

    // Check cache
    if (_cache.TryGetValue(
        cacheKey, out StudentModel? cachedStudent))
    {
        return cachedStudent;
    }

    // Fetch from database
    StudentModel? student =
        _studentRepository.getStudentById(studentId);

    // Cache only if student exists
    if (student != null)
    {
        int minutes = _configuration.GetValue<int>(
            "Caching:StudentCacheDurationMinutes", 5);

        var options = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(minutes));

        _cache.Set(cacheKey, student, options);
    }
    return student;
    }
}
