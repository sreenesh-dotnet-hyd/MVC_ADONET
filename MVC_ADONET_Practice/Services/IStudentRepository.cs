using MVC_ADONET_Practice.Models;

namespace MVC_ADONET_Practice.Services
{
    public interface IStudentRepository
    {
        void AddStudent(string name, int id, int age);
        void DeleteStudent(int id);

        void UpdateStudent(string name, int id, int age);

        public Student getStudentById(int id);

        public List<Student> getAllStudents();

    }
}
