# API Endpoints – Student Data Service

Base URL:

```text
https://localhost:YOUR_PORT/api/students
```

Replace `YOUR_PORT` with the port displayed when you run the application.

For JSON requests, select **Body → raw → JSON** in Postman and set the `Content-Type` header to `application/json`.

## 1. Get All Students

**HTTP Method:** GET

```http
GET /api/students
```

Returns all students with their course details.

## 2. Get Student By ID

**HTTP Method:** GET

```http
GET /api/students/1
```

Replace `1` with the required student ID.

## 3. Add Student

**HTTP Method:** POST

```http
POST /api/students
```

**Request Body:**

```json
{
  "name": "Rahul Sharma",
  "rollNo": "BSC101",
  "courseId": 1
}
```

The course ID must exist in the Courses table.

## 4. Update Student

**HTTP Method:** PUT

```http
PUT /api/students
```

**Request Body:**

```json
{
  "studentId": 1,
  "name": "Rahul Sharma Updated",
  "rollNo": "BSC101",
  "courseId": 1
}
```

Replace the student ID and other values with the record you want to update.

## 5. Delete Student

**HTTP Method:** DELETE

```http
DELETE /api/students?studentId=1
```

Replace `1` with the student ID you want to delete.

## 6. Get Students Using Disconnected Architecture

**HTTP Method:** GET

```http
GET /api/students/Disconnected
```

Returns student data retrieved using `SqlDataAdapter` and `DataSet`.

## 7. Create Course With Multiple Students (Transaction)

**HTTP Method:** POST

```http
POST /api/students/StudentsWithCourse
```

**Request Body:**

```json
{
  "courseName": "BSc Data Science",
  "students": [
    {
      "name": "Amit Kumar",
      "rollNo": "DS101"
    },
    {
      "name": "Priya Sharma",
      "rollNo": "DS102"
    }
  ]
}
```

Creates a course and its students within a SQL transaction. If an operation fails, the transaction is rolled back.

## HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 | Request successful |
| 201 | Resource created |
| 400 | Invalid request |
| 404 | Resource not found |

## Caching

The application uses `IMemoryCache` to cache:

- All students: `students_all`
- Individual students: `student_ID`

Cache duration is configurable in `appsettings.json`:

```json
"Caching": {
  "StudentCacheDurationMinutes": 5
}
```

The application invalidates relevant cache entries after successful insert, update, and delete operations. The student list cache is also invalidated after a successful course-and-students transaction.