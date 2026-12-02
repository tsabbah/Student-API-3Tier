# Student API — 3-Tier Architecture (ASP.NET Core Web API + SQL Server)

A REST API for managing students, built with **ASP.NET Core (.NET 8)** in a **3-tier architecture** (API → Business Layer → Data Access Layer) on top of **SQL Server stored procedures** with **ADO.NET**.
The repository also contains a **console client** that consumes the API with `HttpClient`.

## Architecture

```
ClientApi (console, HttpClient)
        │  HTTP / JSON
        ▼
mainStudentApi            API layer: controllers, validation, HTTP status codes, Swagger, CORS
        │
        ▼
StudentApiBusinessLayer   business objects: AddNew / Update mode and Save()
        │
        ▼
StudentDataAccessLayer    ADO.NET: SqlConnection, SqlCommand, stored procedures, DTOs
        │
        ▼
SQL Server (StudentsDB)   Students table + 7 stored procedures
```

Each layer only talks to the layer directly below it, and data moves between layers as a `StudentsDTO`.

## Endpoints

| Method | Route | Description | Responses |
|---|---|---|---|
| GET | `/api/Students/GetAllStudents` | All students | 200, 404 |
| GET | `/api/Students/PassedStudents` | Students with grade ≥ 50 | 200, 404 |
| GET | `/api/Students/AvgGrade` | Average grade | 200, 404 |
| GET | `/api/Students/StudentByID/{id}` | One student | 200, 400, 404 |
| POST | `/api/Students/AddNewStudent` | Add a student (JSON body) | 201, 400 |
| PUT | `/api/Students/UpdateStudent/{id}` | Update a student | 200, 400, 404 |
| DELETE | `/api/Students/DeleteStudent/{id}` | Delete a student | 200, 400, 404 |

Input is validated in the controller: the name is required and age and grade must be valid. `POST` returns **201 Created** with the location of the new student.

## Database

`Database/StudentsDB.sql` creates the `StudentsDB` database, the `Students` table, sample data and the stored procedures the data layer uses:

`SP_GetAllStudents` · `SP_GetPassedStudents` · `SP_GetAverageGrade` · `SP_GetStudentById` · `SP_AddStudent` (returns the new Id through an `OUTPUT` parameter) · `SP_UpdateStudent` · `SP_DeleteStudent`

## How to run

1. Run `Database/StudentsDB.sql` in SQL Server Management Studio.
2. Check the connection string in `StudentDataAccessLayer/DataAccessLayer.cs`. The default uses Windows authentication on the local server:

   ```
   Server=.; Database=StudentsDB; Integrated Security=True; TrustServerCertificate=True
   ```

3. Open `mainStudentApi/mainStudentApi.sln` in Visual Studio 2022 (.NET 8) and run it. Swagger opens at `https://localhost:7022/swagger`.
4. To try the client, keep the API running and run `ClientApi/ClientApi.sln`. It lists all students, passed students and the average, gets one student, deletes one and updates another.

## Technologies

C# · ASP.NET Core Web API (.NET 8) · ADO.NET (`Microsoft.Data.SqlClient`) · SQL Server stored procedures · 3-tier architecture · DTOs · Swagger / OpenAPI · CORS · HttpClient
