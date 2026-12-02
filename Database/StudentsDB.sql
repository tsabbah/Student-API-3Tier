IF DB_ID('StudentsDB') IS NULL
    CREATE DATABASE StudentsDB;
GO

USE StudentsDB;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
GO

CREATE TABLE dbo.Students (
    Id    INT IDENTITY(1,1) PRIMARY KEY,
    Name  NVARCHAR(100) NOT NULL,
    Age   INT           NOT NULL,
    Grade INT           NOT NULL
);
GO

INSERT INTO dbo.Students (Name, Age, Grade) VALUES
(N'Ali Ahmed', 20, 88),
(N'Fadi Khalil', 22, 77),
(N'Ola Jaber', 21, 66),
(N'Alia Maher', 19, 44),
(N'Omar Nasser', 23, 35);
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAllStudents
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Age, Grade FROM dbo.Students;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetPassedStudents
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Age, Grade FROM dbo.Students WHERE Grade >= 50;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetAverageGrade
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AVG(CAST(Grade AS FLOAT)) FROM dbo.Students;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_GetStudentById
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Age, Grade FROM dbo.Students WHERE Id = @StudentId;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AddStudent
    @Name NVARCHAR(100),
    @Age INT,
    @Grade INT,
    @NewStudentId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Students (Name, Age, Grade) VALUES (@Name, @Age, @Grade);
    SET @NewStudentId = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_UpdateStudent
    @StudentId INT,
    @Name NVARCHAR(100),
    @Age INT,
    @Grade INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Students SET Name = @Name, Age = @Age, Grade = @Grade WHERE Id = @StudentId;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_DeleteStudent
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Students WHERE Id = @StudentId;
    SELECT @@ROWCOUNT;
END
GO
