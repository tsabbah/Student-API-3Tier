using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StudentApiBusinessLayer;
using StudentDataAccessLayer;
using static StudentDataAccessLayer.DataAccessLayer;

namespace mainStudentApi.Controllers
{

    [Route("api/Students")]
    [ApiController]

    public class MyFirstApiController : ControllerBase
    {


        [HttpGet("GetAllStudents")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<IEnumerable<StudentsDTO>> GetAllStudents()
        {
            var students = StudentBusinessLayer.GetAllStudents();

            if (students == null || students.Count == 0)
                return NotFound("No students found.");

            return Ok(students);

        }


        [HttpGet("PassedStudents")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<IEnumerable<StudentsDTO>> GetPassedStudents()
        {
            var PassedStudents = StudentBusinessLayer.GetAllPassedStudents();

            if (PassedStudents == null || PassedStudents.Count == 0)
                return NotFound("No Passed Students Found");

            return Ok(PassedStudents);

        }


        [HttpGet("AvgGrade")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<double> GetAvgGrade()
        {
            Double AvgGrade = StudentBusinessLayer.GetAvgGrade();

            if (AvgGrade == 0)
                return NotFound("No Passed Students Found");

            return Ok(AvgGrade);

        }


        [HttpGet("StudentByID/{Id}", Name = "GetStudentByID")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<StudentsDTO> GetStudentByID(int Id)
        {
            if (Id < 1)
                return BadRequest($"Error ID: {Id} Enter");

            StudentBusinessLayer Student = StudentBusinessLayer.GetStudentByID(Id);

            if (Student == null)
                return NotFound($"No Students By ID: {Id} Found");

            StudentsDTO studentSDTO = Student.getSDTO;

            return Ok(studentSDTO);

        }


        [HttpPost("AddNewStudent")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]


        public ActionResult<StudentsDTO> AddNewStudent(StudentsDTO NewStudent)
        {

            if (NewStudent.Age <= 0 || string.IsNullOrWhiteSpace(NewStudent.Name) || NewStudent.Grade < 0)
                return BadRequest("Invalid Student Data");


            StudentBusinessLayer student = new StudentBusinessLayer(new StudentsDTO(NewStudent.Id, NewStudent.Name, NewStudent.Age, NewStudent.Grade),StudentBusinessLayer.enMode.AddNew);
            student.Save();

            NewStudent.Id= student.ID;

                return CreatedAtRoute("GetStudentByID", new {id=NewStudent.Id},NewStudent);
        }


        [HttpPut("UpdateStudent/{id}")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]


        public ActionResult<StudentsDTO> UpdateStudent(int id, StudentsDTO Updatestudent)
        {

            if (Updatestudent.Age <= 0 || string.IsNullOrWhiteSpace(Updatestudent.Name) || Updatestudent.Grade < 0)
                return BadRequest("Invalid Student Data");

            StudentBusinessLayer? student = StudentBusinessLayer.GetStudentByID(id);

            if (student == null)
                return NotFound($"Student with ID: {id} Not Found");


            student.Name = Updatestudent.Name;
            student.Age = Updatestudent.Age;
            student.Grade = Updatestudent.Grade;

            student.Save();

                return Ok(student.getSDTO);

        }


        [HttpDelete("DeleteStudent/{id}")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]


        public ActionResult Delete(int id)
        {

            if (id < 1)
                return BadRequest("Invalid Student Data");

            if (!StudentBusinessLayer.DeleteStudent(id))
                return NotFound($"Not Found Data Student by ID: {id}");

            return Ok($"Deleted Student by ID: {id} !");
        }


    }
}
