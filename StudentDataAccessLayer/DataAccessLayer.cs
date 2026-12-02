using Microsoft.Data.SqlClient;
using System.Data;

namespace StudentDataAccessLayer
{


    public class StudentsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Grade { get; set; }


        public StudentsDTO(int id, string name, int age, int grade)
        {
            Id = id;
            Name = name;
            Age = age;
            Grade = grade;
        }
    }


    public class DataAccessLayer
    {


        static readonly string ConnectionString = "Server=.; Database=StudentsDB; Integrated Security=True; TrustServerCertificate=True";


        public static List<StudentsDTO> GetAllStudents()
        {
            List<StudentsDTO> StudentsList = new List<StudentsDTO>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllStudents", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    connection.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        StudentsList.Add(
                            new StudentsDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Name")),
                                reader.GetInt32(reader.GetOrdinal("Age")),
                                reader.GetInt32(reader.GetOrdinal("Grade"))

                                ));
                    }

                }
            }

            return StudentsList;

        }


        public static List<StudentsDTO> GetAllPassedStudents()
        {

            List<StudentsDTO> PassedStudents = new List<StudentsDTO>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetPassedStudents", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        PassedStudents.Add(

                            new StudentsDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Name")),
                                reader.GetInt32(reader.GetOrdinal("Age")),
                                reader.GetInt32(reader.GetOrdinal("Grade"))
                                ));
                    }

                }
            }
            return PassedStudents;
        }


        public static Double GetAvgGrade()
        {

            Double AvgGrade = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAverageGrade", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    var R = cmd.ExecuteScalar();

                    if (R != DBNull.Value && Double.TryParse(R.ToString(), out Double r))
                        AvgGrade = r;

                    else
                        AvgGrade = 0;
                }
            }
            return AvgGrade;
        }


        public static StudentsDTO GetStudentByID(int Id)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetStudentById", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentId", Id);

                    connection.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new StudentsDTO(

                             reader.GetInt32(reader.GetOrdinal("Id")),
                             reader.GetString(reader.GetOrdinal("Name")),
                             reader.GetInt32(reader.GetOrdinal("Age")),
                             reader.GetInt32(reader.GetOrdinal("Grade"))
                             );
                    }
                }
            }
            return null;
        }


        public static int AddNewStudent(StudentsDTO studentsDTO)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_AddStudent", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", studentsDTO.Name);
                    cmd.Parameters.AddWithValue("@Age", studentsDTO.Age);
                    cmd.Parameters.AddWithValue("@Grade", studentsDTO.Grade);

                    var OutputID = new SqlParameter("@NewStudentId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    cmd.Parameters.Add(OutputID);

                    connection.Open();
                    cmd.ExecuteNonQuery();

                    return (int)OutputID.Value;
                }
            }
        }


        public static bool UpdateStudent(StudentsDTO studentsDTO)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_UpdateStudent", connection))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@StudentId", studentsDTO.Id);
                    cmd.Parameters.AddWithValue("@Name", studentsDTO.Name);
                    cmd.Parameters.AddWithValue("@Age", studentsDTO.Age);
                    cmd.Parameters.AddWithValue("@Grade", studentsDTO.Grade);

                    connection.Open();
                    cmd.ExecuteNonQuery();

                    return true;


                }

            }
        }


        public static bool DeleteStudent(int id)
        {

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_DeleteStudent", connection))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@StudentId", id);

                    connection.Open();
                  int r=(int)cmd.ExecuteScalar();

                    return (r==1);

                }

            }
        }


    }
}
