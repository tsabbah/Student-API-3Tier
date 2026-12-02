using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Text.Json.Nodes;
using System.Text;
using System.Reflection.Metadata.Ecma335;
using System.Net.Cache;


namespace ClientApi
{
    public class Program
    {


        public static readonly HttpClient httpClient=new HttpClient();


        static async Task Main(string[] args)
        {

          httpClient.BaseAddress=new Uri("https://localhost:7022/api/Students/");

            await GetAllStudents();
            await GetPassedStudents();
            await GetAvgGradeStudents();
            await GetStudentByID(2);
            await DeleteStudent(4);

            clsStudents s = new clsStudents(){
                Id=3, Name="Ali Osama",Age= 55,Grade= 87
            };

            await UpdateStudent(3,s);
        }


        static async Task GetAllStudents()
        {
            try
            {
                var students = await httpClient.GetFromJsonAsync<List<clsStudents>>("GetAllStudents");

                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.Id}, Name: {student.Name},Grade: {student.Grade},Age: {student.Age}");
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }


        static async Task GetPassedStudents()
        {
            Console.WriteLine("\n\n======================================\n\n");

            try
            {
                var PassedStudents = await httpClient.GetFromJsonAsync<List<clsStudents>>("PassedStudents");

                foreach (var students in PassedStudents)
                {
                    Console.WriteLine($"Name: {students.Name},Age: {students.Age},Grade: {students.Grade}");
                }
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

        }


        static async Task GetAvgGradeStudents()
        {

            Console.WriteLine("\n\n======================================\n\n");

            var AvgStudentsGarde = await httpClient.GetFromJsonAsync<Double>("AvgGrade");

            Console.WriteLine($"Grade Students Avarage= {AvgStudentsGarde}");
        }


        static async Task GetStudentByID(int id)
        {
            Console.WriteLine("\n\n================================\n\n");

            var Student = await httpClient.GetFromJsonAsync<clsStudents>($"StudentByID/{id}");

            Console.WriteLine($"Id: {Student.Id},Name: {Student.Name}, Age: {Student.Age},Grade: {Student.Grade}");

        }


        static async Task DeleteStudent(int id)
        {
            Console.WriteLine("\n\n============================\n\n");

            var response = await httpClient.DeleteAsync($"DeleteStudent/{id}");

            if (response.IsSuccessStatusCode)
                Console.WriteLine($"The student with ID: {id} is Deleted");
            else
                Console.WriteLine($"Delete failed: {response.StatusCode}");


        }


        static async Task UpdateStudent(int id, clsStudents s)
        {
            Console.WriteLine("\n\n============================\n\n");

            var response = await httpClient.PutAsJsonAsync($"UpdateStudent/{id}", s);

            if (response.IsSuccessStatusCode)
                Console.WriteLine($"The student with ID: {id} is Updated");
            else
                Console.WriteLine($"Update failed: {response.StatusCode}");
        }


        public class clsStudents
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Grade { get; set; }
            public int Age { get; set; }

        }


    }
}
