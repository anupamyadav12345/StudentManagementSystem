using Microsoft.Data.SqlClient;
using StudentDataService.Data;
using StudentDataService.Models;
using System.Data;
using System.Data.SqlTypes;

namespace StudentDataService.Repositories;


public class StudentRepository
{
    private readonly DatabaseConnection _databaseConnection;

    public StudentRepository(DatabaseConnection databaseConnection)
    {
        _databaseConnection = databaseConnection;
    }

    // READ: Get all students
    public List<StudentModel> GetAllStudents()
    {
        List<StudentModel> students = new();

        using SqlConnection connection =
            _databaseConnection.CreateConnection();

        connection.Open();

        string sql = """
            SELECT
                s.StudentId,
                s.Name,
                s.RollNo,
                s.CourseId,
                c.CourseName
            FROM Students s
            INNER JOIN Courses c
                ON s.CourseId = c.CourseId;
            """;

        using SqlCommand command = new SqlCommand(sql, connection);

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            StudentModel student = new StudentModel
            {
                StudentId = reader.GetInt32(0),
                Name = reader.GetString(1),
                RollNo = reader.GetString(2),
                CourseId = reader.GetInt32(3),

                Course = new Course
                {
                    CourseId = reader.GetInt32(3),
                    CourseName = reader.GetString(4)
                }
            };

            students.Add(student);
        }

        return students;
    }

    public StudentModel getStudentById(int studentId)
    {
        using SqlConnection connection =
            _databaseConnection.CreateConnection();

        connection.Open();

        string sql = """
            SELECT
                s.StudentId,
                s.Name,
                s.RollNo,
                s.CourseId,
                c.CourseName
            FROM Students s
            INNER JOIN Courses c
                ON s.CourseId = c.CourseId
                WHERE s.StudentId = @StudentId
            """;

        SqlCommand sqlCommand = new SqlCommand(sql, connection);

        sqlCommand.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

        using SqlDataReader reader = sqlCommand.ExecuteReader();


        if (reader.Read())
        {
            return new StudentModel
            {
                StudentId = reader.GetInt32(0),
                Name = reader.GetString(1),
                RollNo = reader.GetString(2),
                CourseId = reader.GetInt32(3),

                Course = new Course
                {
                    CourseId = reader.GetInt32(3),
                    CourseName = reader.GetString(4)
                }
            };
        }

        return new StudentModel();
    }

    public bool courseExists(int courseId)
    {
        using SqlConnection sqlConnection = _databaseConnection.CreateConnection();

        sqlConnection.Open();

        string sql = """
                    SELECT Count(1)
                    from Courses
                    where courseId = @courseId;
                """;

        using SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);

        sqlCommand.Parameters.Add("@courseId", SqlDbType.Int).Value = courseId;

        int count = (int)sqlCommand.ExecuteScalar();

        return count > 0;

    }

    public int addStudent(StudentModel student)
    {
        using SqlConnection sqlConnection = _databaseConnection.CreateConnection();

        sqlConnection.Open();

        string sql = """
                       INSERT INTO Students(Name,RollNo,CourseId)
                       output inserted.StudentId
                       values(@name,@rollno,@courseId);
                    """;

        using SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
        sqlCommand.Parameters.Add("@name", SqlDbType.VarChar, 100).Value = student.Name;
        sqlCommand.Parameters.Add("@rollno", SqlDbType.VarChar, 20).Value = student.RollNo;
        sqlCommand.Parameters.Add("@courseId", SqlDbType.Int).Value = student.CourseId;

        int id = (int)sqlCommand.ExecuteScalar();

        return id;
    }


    public StudentModel getStudent()
    {
        return new StudentModel();
    }

    public bool UpdateStudentbyId(StudentModel student)
    {
        using SqlConnection sqlConnection = _databaseConnection.CreateConnection();

        sqlConnection.Open();

        string sql = """
                        UPDATE Students
                        SET Name = @Name,
                            RollNo = @RollNo,
                            CourseId = @CourseId
                        WHERE StudentId = @StudentId;
                    """;

        using SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
        sqlCommand.Parameters.Add("@name", SqlDbType.VarChar, 100).Value = student.Name;
        sqlCommand.Parameters.Add("@rollno", SqlDbType.VarChar, 20).Value = student.RollNo;
        sqlCommand.Parameters.Add("@courseId", SqlDbType.Int).Value = student.CourseId;
        sqlCommand.Parameters.Add("@StudentId", SqlDbType.Int).Value = student.StudentId;

        int rowsAffected = (int)sqlCommand.ExecuteNonQuery();
        return rowsAffected > 0;
    }

    public bool deleteStudent(int studentId)
    {
        using SqlConnection sqlConnection = _databaseConnection.CreateConnection();

        sqlConnection.Open();

        string sql = """
                        Delete FROM Students
                        WHERE StudentId = @studentId
                    """;

        SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);

        sqlCommand.Parameters.Add("@studentId", SqlDbType.Int).Value = studentId;
        int rowsAffected = sqlCommand.ExecuteNonQuery();

        return rowsAffected > 0;

    }

    public DataSet getStudentsDisconnected()
    {
        DataSet dataSet = new DataSet();

        using SqlConnection sqlConnection =
       _databaseConnection.CreateConnection();

        string sql = """
                    SELECT
                    s.StudentId,
                    s.Name,
                    s.RollNo,
                    s.CourseId,
                    c.CourseName
                    FROM Students s
                    INNER JOIN Courses c
                        ON s.CourseId = c.CourseId;
                    """;

        using SqlDataAdapter dataAdapter = new SqlDataAdapter(sql, sqlConnection);

        dataAdapter.Fill(dataSet, "Students");

        return dataSet;
    }

    public int CreateCourseWithStudents(CreateCourseWithStudentsModel model)
    {
        using SqlConnection connection =
            _databaseConnection.CreateConnection();

        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            string courseQuery = """
            INSERT INTO Courses (CourseName)
            OUTPUT INSERTED.CourseId
            VALUES (@CourseName);
            """;

            int courseId;

            using (SqlCommand command = new SqlCommand(
                courseQuery, connection, transaction))
            {
                command.Parameters.Add(
                    "@CourseName", SqlDbType.VarChar, 100
                ).Value = model.CourseName;

                courseId = (int)command.ExecuteScalar()!;
            }


            string studentQuery = """
            INSERT INTO Students (Name, RollNo, CourseId)
            VALUES (@Name, @RollNo, @CourseId);
            """;

            foreach (StudentModel student in model.Students)
            {
                using SqlCommand command = new SqlCommand(
                    studentQuery, connection, transaction);

                command.Parameters.Add(
                    "@Name", SqlDbType.VarChar, 100
                ).Value = student.Name;

                command.Parameters.Add(
                    "@RollNo", SqlDbType.VarChar, 20
                ).Value = student.RollNo;

                command.Parameters.Add(
                    "@CourseId", SqlDbType.Int
                ).Value = courseId;

                command.ExecuteNonQuery();
            }

            // Commit everything
            transaction.Commit();

            return courseId;
        }
        catch
        {
            // Undo everything if something fails
            transaction.Rollback();

            throw;
        }
    }


}

