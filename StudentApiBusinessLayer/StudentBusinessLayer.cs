using Microsoft.Data.SqlClient;
using StudentDataAccessLayer;
using System.ComponentModel;
using System.Data;
using System.ComponentModel.Design;

namespace StudentApiBusinessLayer
{
    public class StudentBusinessLayer
    {

        public enum enMode { AddNew,Update };
        public enMode Mode=enMode.AddNew;


        public int ID {  get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Grade { get; set; }


        public StudentBusinessLayer (StudentsDTO SDTO,enMode cMode = enMode.AddNew)
        {
            this.ID = SDTO.Id;
            this.Name = SDTO.Name;
            this.Age = SDTO.Age;
            this.Grade = SDTO.Grade;

            this.Mode = cMode;
        }


        public StudentsDTO getSDTO
        {
            get { return (new StudentsDTO(this.ID, this.Name, this.Age, this.Grade)); }
        }


        public static List<StudentsDTO> GetAllStudents()
        {
            return DataAccessLayer.GetAllStudents();
        }


        public static List<StudentsDTO> GetAllPassedStudents()
        {
            return DataAccessLayer.GetAllPassedStudents();
        }


        public static Double GetAvgGrade()
        {
            return DataAccessLayer.GetAvgGrade();
        }


        public static StudentBusinessLayer GetStudentByID(int Id)
        {
            StudentsDTO SDTO=DataAccessLayer.GetStudentByID(Id);

            if(SDTO!=null)
                return new StudentBusinessLayer(SDTO,enMode.Update);

            return null;
        }


        private bool _AddNew()
        {
            this.ID = DataAccessLayer.AddNewStudent(getSDTO);

            return (ID != -1);
        }


        private bool _Update()
        {

            return DataAccessLayer.UpdateStudent(getSDTO);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _Update();

            }
             return false;
        }


        public static bool DeleteStudent(int id)
        {
            return DataAccessLayer.DeleteStudent(id);
        }


    }
}
